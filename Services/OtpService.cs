namespace leetcode.Services;

using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.StackExchangeRedis;
using Microsoft.Extensions.Options;
using MimeKit;

public class OtpService
{
    private readonly IDistributedCache _cache;
    public OtpService(IDistributedCache cache)
    {
        _cache = cache;
    }
    public async Task<string> OtpServiceAsync(string email)
    {
        string key =$"otp_{email}";
        string? data=await _cache.GetStringAsync(key);
        if (data != null)
        {
            return "otp not expired cant request for other if not expired";
        }
        bool isSuccess=await SendOtpServiceAsync(email);
        if (isSuccess)
        {
            return "otp sent successfully,please check your emails for otp";
        }
        return "failed to send,try again";
    }
    public async Task<bool> SendOtpServiceAsync(string recipientEmail)
    {
        //step 1:generate otp
        string rawOtp=RandomNumberGenerator.GetInt32(100000,999999).ToString();
        //step 2:hash it and store it
        string hashed=ComputeHash(rawOtp);
        string cacheKey = $"otp_{recipientEmail}";
        var cacheOptions = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
        };
        await _cache.SetStringAsync(cacheKey, hashed, cacheOptions);
        //step 3:send email
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress("DisplayName", "SenderEmail"));
        message.ReplyTo.Add(new MailboxAddress("Do Not Reply", "ReplyToEmail"));
        message.To.Add(new MailboxAddress("User", recipientEmail));
        message.Subject = $"[{rawOtp}] Your Verification Code";
        message.Body = new TextPart("plain")
        {
            Text = $"Your verification code is: {rawOtp}. It will expire automatically in 5 minutes."
        };
        using(var client=new SmtpClient())
        {
            try
            {
                await client.ConnectAsync(_settings.Host, _settings.Port, SecureSocketOptions.StartTls);
                await client.AuthenticateAsync(_settings.SenderEmail, _settings.AppPassword);
                await client.SendAsync(message);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[SMTP Error] {ex.Message}");
                return false;
            }
            finally
            {
                await client.DisconnectAsync(true);
            }
        }
    }
    public async Task<bool> VerifyOtpAsync(string recipientEmail,string Otp)
    {
        //check if mail is present in cache
        string Key = $"otp_{recipientEmail}";
        string? cachedOtp = await _cache.GetStringAsync(Key);
        if (cachedOtp == null)
        {
            return false;
        }
        string com_hash = ComputeHash(Otp);
        if (com_hash == cachedOtp)
        {
            await _cache.RemoveAsync(Key);
            return true;
        }
        return false;
    }
    private static string ComputeHash(string raw)
    {
        using(var  sha=SHA256.Create()){
            byte[] rawhash=sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
            return Convert.ToHexString(rawhash);
        }
    }
}