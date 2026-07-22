using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Velmora.Data.Context;
using Velmora.Data.Entities;
using Velmora.Models;
using Velmora.ViewModels;

namespace Velmora.Service
{
    public interface IAccountService
    {
        Task RegisterAsync(RegisterViewModel registerView);

        Task<bool> VerifyOtpAsync(string email, string otp);

        Task<AppUser?> LoginAsync(loginViewModel loginViewModel);

    }
    public class AccountService : IAccountService
    {
        private readonly VelomraContext _context;
        private readonly IEmailService _emailService;
        private readonly PasswordHasher<AppUser> _passwordHasher;

        public AccountService(VelomraContext context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
            _passwordHasher = new PasswordHasher<AppUser>();
        }

        

        public async Task RegisterAsync(RegisterViewModel registerView)
        {
            var emailExists = await _context.Users.AnyAsync(u => u.Email == registerView.Email);
            
            if (emailExists)
            {
                throw new InvalidOperationException("Email already exists.");
            }

            Random random = new Random();
            string otp = random.Next(100000, 999999).ToString();

            PendingUser pendingUser = new PendingUser
            {
                FullName = registerView.FullName,
                Email = registerView.Email,
                Password = registerView.Password,
                otp = otp,
                ExpiryDate = DateTime.Now.AddMinutes(5)
            };

            _context.PendingUsers.Add(pendingUser);
            
            await _context.SaveChangesAsync();
            await _emailService.SendOtpEmailAsync(registerView.Email, otp);
        }

        public async Task<bool> VerifyOtpAsync(string email, string otp)
        {
            var pendinguser = await _context.PendingUsers.FirstOrDefaultAsync( p=>p.Email == email && p.otp == otp);

            if(pendinguser == null) 
                return false;
            if (pendinguser.ExpiryDate < DateTime.Now)
                return false;

            AppUser user = new AppUser();
            
            user.FullName = pendinguser.FullName;
            user.Email = pendinguser.Email;
            user.Password = _passwordHasher.HashPassword(user, pendinguser.Password);

            _context.Users.Add(user);

            _context.PendingUsers.Remove(pendinguser);
            await _context.SaveChangesAsync();
            return true;
        }



        public async Task<AppUser?> LoginAsync(loginViewModel loginViewModel)
        {
            var user = await _context.Users.FirstOrDefaultAsync(U => U.Email == loginViewModel.Email);

            if (user == null)
                return null;

            var result = _passwordHasher.VerifyHashedPassword(user, user.Password, loginViewModel.Password);

            if(result == PasswordVerificationResult.Failed)
                return null;



            return user;
        }
    }
}
