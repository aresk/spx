
using System;
using System.Data.Common;
using System.Threading;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Http;

namespace SpreeXp.API.Utiliy
{
    /// <summary>
    /// Preserve HttpContext.Current across async/await calls.  
    /// Usage: Set it at beginning of request and clear at end of request.
    /// </summary>
    public static class HttpContextProvider
    {
        private const string DbTransactionKey = "DB_CURRENT_TRANSACTION";
        /// <summary>
        /// Property to help ensure a non-null HttpContext.Current.
        /// Accessing the property will also set the original HttpContext.Current if it was null.
        /// </summary>
        public static HttpContext Current
        {
            get
            {
                return m_httpContextAccessor.HttpContext;

            }
        }

        public static string GetCurrentUrl()
        {
            var request = Current?.Request;
            return $"{request?.Scheme}://{request?.Host}{request?.Path}{request?.QueryString}";
        }

        public static void SetDBTransaction(DbTransaction transaction)
        {
            if (Current != null)
            {
                if (transaction == null)
                {
                    Current.Items.Remove(DbTransactionKey);
                    return;
                }

                Current.Items.Remove(DbTransactionKey);
                Current.Items.Add(DbTransactionKey, transaction);
            }
        }

        public static DbTransaction CurrentDbTransaction
        {
            get
            {
                try
                {
                    if (Current != null)
                    {
                        Current.Items.TryGetValue(DbTransactionKey, out object transaction);
                        return (DbTransaction)transaction;
                    }
                }
                catch
                {
                    //nothing to do here it should still work.
                }

                return null;
            }
        }

        private static Microsoft.AspNetCore.Http.IHttpContextAccessor m_httpContextAccessor;


        public static void Configure(Microsoft.AspNetCore.Http.IHttpContextAccessor httpContextAccessor)
        {
            m_httpContextAccessor = httpContextAccessor;
        }



    }
}
