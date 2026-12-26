using System;
using System.Security.Cryptography;
using System.Web;
using System.Web.Caching;
using System.Web.SessionState;
using NirmaanX.Web.Models;

namespace NirmaanX.Web.Helpers
{
    public static class SessionRenewalHelper
    {
        // =====================================================
        // CONFIGURATION
        // =====================================================

        private const string CookieName =
            "NirmaanX_LoginRenewal";

        private const string CachePrefix =
            "NirmaanX_Renewal_";

        private const int ExpirySeconds = 60;


        // =====================================================
        // BEGIN SESSION RENEWAL
        // =====================================================

        public static void BeginRenewal(UserModel user)
        {
            if (user == null ||
                user.UserID <= 0 ||
                !user.IsActive ||
                user.Roles == null ||
                user.Roles.Count == 0)
            {
                throw new ArgumentException(
                    "Invalid authenticated user.");
            }

            HttpContext context = HttpContext.Current;

            if (context == null ||
                context.Session == null)
            {
                throw new InvalidOperationException(
                    "Session is unavailable.");
            }

            if (!context.Request.IsSecureConnection)
            {
                throw new InvalidOperationException(
                    "HTTPS is required for login.");
            }

            // Generate a secure one-time token

            string token = GenerateToken();

            // Store only required session information

            UserModel sessionUser = new UserModel
            {
                UserID = user.UserID,
                FullName = user.FullName,
                Email = user.Email,
                IsActive = user.IsActive,
                Roles = new System.Collections.Generic.List<string>(
                    user.Roles)
            };

            // Temporarily store authenticated user

            HttpRuntime.Cache.Insert(
                CachePrefix + token,
                sessionUser,
                null,
                DateTime.UtcNow.AddSeconds(ExpirySeconds),
                Cache.NoSlidingExpiration);

            // Remove previous session

            context.Session.Clear();

            context.Session.Abandon();

            SessionIDManager manager =
                new SessionIDManager();

            manager.RemoveSessionID(context);

            // Create secure temporary cookie

            HttpCookie cookie =
                new HttpCookie(CookieName, token);

            cookie.HttpOnly = true;

            cookie.Secure = true;

            cookie.SameSite = SameSiteMode.Strict;

            cookie.Path = "/";

            cookie.Expires =
                DateTime.UtcNow.AddSeconds(ExpirySeconds);

            context.Response.Cookies.Set(cookie);
        }


        // =====================================================
        // CHECK PENDING SESSION RENEWAL
        // =====================================================

        public static bool HasPendingRenewal()
        {
            HttpContext context = HttpContext.Current;

            if (context == null)
            {
                return false;
            }

            HttpCookie cookie =
                context.Request.Cookies[CookieName];

            return cookie != null &&
                !string.IsNullOrWhiteSpace(cookie.Value);
        }


        // =====================================================
        // COMPLETE SESSION RENEWAL
        // =====================================================

        public static bool CompleteRenewal()
        {
            HttpContext context = HttpContext.Current;

            if (context == null ||
                context.Session == null ||
                !context.Request.IsSecureConnection)
            {
                return false;
            }

            HttpCookie cookie =
                context.Request.Cookies[CookieName];

            if (cookie == null ||
                string.IsNullOrWhiteSpace(cookie.Value))
            {
                return false;
            }

            string token = cookie.Value;

            // Remove temporary browser cookie

            ClearRenewalCookie();

            if (token.Length != 64)
            {
                return false;
            }

            // Consume one-time authentication token

            UserModel user =
                HttpRuntime.Cache.Remove(
                    CachePrefix + token) as UserModel;

            if (user == null ||
                user.UserID <= 0 ||
                !user.IsActive ||
                user.Roles == null ||
                user.Roles.Count == 0)
            {
                return false;
            }

            // Initialize authenticated session

            context.Session.Clear();

            SessionHelper.SetUserSession(user);

            return SessionHelper.IsLoggedIn();
        }


        // =====================================================
        // GENERATE SECURE RANDOM TOKEN
        // =====================================================

        private static string GenerateToken()
        {
            byte[] bytes = new byte[32];

            using (RandomNumberGenerator rng =
                RandomNumberGenerator.Create())
            {
                rng.GetBytes(bytes);
            }

            return BitConverter.ToString(bytes)
                .Replace("-", string.Empty);
        }


        // =====================================================
        // REMOVE TEMPORARY COOKIE
        // =====================================================

        private static void ClearRenewalCookie()
        {
            HttpContext context = HttpContext.Current;

            if (context == null)
            {
                return;
            }

            HttpCookie cookie =
                new HttpCookie(CookieName, string.Empty);

            cookie.HttpOnly = true;

            cookie.Secure = true;

            cookie.SameSite = SameSiteMode.Strict;

            cookie.Path = "/";

            cookie.Expires =
                DateTime.UtcNow.AddDays(-1);

            context.Response.Cookies.Set(cookie);
        }
    }
}