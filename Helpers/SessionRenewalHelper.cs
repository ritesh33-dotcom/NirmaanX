using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Web;
using System.Web.Caching;
using System.Web.SessionState;
using NirmaanX.Web.Models;

namespace NirmaanX.Web.Helpers
{
    public static class SessionRenewalHelper
    {
        private const string CookieName =
            "NirmaanX_LoginRenewal";

        private const string CachePrefix =
            "NirmaanX_Renewal_";

        private const int ExpirySeconds = 60;


        // =============================================
        // BEGIN SESSION RENEWAL
        // =============================================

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
                context.Session == null ||
                !context.Request.IsSecureConnection)
            {
                throw new InvalidOperationException(
                    "An HTTPS session is required.");
            }

            UserModel sessionUser = new UserModel
            {
                UserID = user.UserID,
                FullName = user.FullName,
                Email = user.Email,
                IsActive = user.IsActive,
                Roles = new List<string>(user.Roles)
            };

            byte[] bytes = new byte[32];

            using (RandomNumberGenerator rng =
                RandomNumberGenerator.Create())
            {
                rng.GetBytes(bytes);
            }

            string token = BitConverter
                .ToString(bytes)
                .Replace("-", "");

            DateTime expires =
                DateTime.UtcNow.AddSeconds(ExpirySeconds);

            context.Session.Clear();

            context.Session.Abandon();

            SessionIDManager manager =
                new SessionIDManager();

            manager.RemoveSessionID(context);

            HttpRuntime.Cache.Insert(
                CachePrefix + token,
                sessionUser,
                null,
                expires,
                Cache.NoSlidingExpiration);

            SetCookie(context, token, expires);
        }


        // =============================================
        // CHECK PENDING RENEWAL
        // =============================================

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


        // =============================================
        // COMPLETE SESSION RENEWAL
        // =============================================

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

            if (cookie == null)
            {
                return false;
            }

            string token = cookie.Value;

            SetCookie(
                context,
                string.Empty,
                DateTime.UtcNow.AddDays(-1));

            if (string.IsNullOrEmpty(token) ||
                token.Length != 64)
            {
                return false;
            }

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

            context.Session.Clear();

            SessionHelper.SetUserSession(user);

            return SessionHelper.IsLoggedIn() &&
                SessionHelper.GetUserID() == user.UserID;
        }


        // =============================================
        // SET SECURE COOKIE
        // =============================================

        private static void SetCookie(
            HttpContext context,
            string token,
            DateTime expires)
        {
            HttpCookie cookie =
                new HttpCookie(CookieName, token);

            cookie.HttpOnly = true;
            cookie.Secure = true;
            cookie.SameSite = SameSiteMode.Strict;
            cookie.Path = "/";
            cookie.Expires = expires;

            context.Response.Cookies.Set(cookie);
        }
    }
}