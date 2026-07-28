using CommonServices.AppSettings;
using CommonServices.DataHandling;
using ModelEntities.SystemManageModel;
using ModelEntities.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommonServices.Password
{
    public class PasswordService
    {
        public string PasswordHash(string password, int PasswordFormat, string PasswordSalt)
        {
            if (PasswordSalt == null)
            {
                return string.Empty;
            }
            string pass = EncDecEngine.HashedString(password, PasswordFormat, PasswordSalt);
            return pass;
        }
        public string PasswordSalt()
        {
            return Guid.NewGuid().ToString();
        }
        public int NewPasswordFormat()
        {
            Random random = new Random();
            int code = random.Next(10000, 99999);
            return code;
        }
        /// <summary>
        /// Generates a random password satisfying RegisterationInfo.Password's complexity rule
        /// (lower+upper+digit+special char, 8+ length) so it can be used for auto-created accounts.
        /// </summary>
        public string PasswordGenerateComplex()
        {
            const string lower = "abcdefghijkmnpqrstuvwxyz";
            const string upper = "ABCDEFGHJKLMNPQRSTUVWXYZ";
            const string digits = "23456789";
            const string special = "#$^+=!*()@%&";
            const string all = lower + upper + digits + special;
            Random random = new Random();
            List<char> chars = new List<char>
            {
                lower[random.Next(lower.Length)],
                upper[random.Next(upper.Length)],
                digits[random.Next(digits.Length)],
                special[random.Next(special.Length)]
            };
            for (int i = chars.Count; i < 10; i++)
            {
                chars.Add(all[random.Next(all.Length)]);
            }
            for (int i = chars.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                (chars[i], chars[j]) = (chars[j], chars[i]);
            }
            return new string(chars.ToArray());
        }
        public string PasswordGenerate()
        {
            int length = 8;
            StringBuilder str_build = new StringBuilder();
            Random random = new Random();
            char letter;
            for (int i = 0; i < length; i++)
            {
                double flt = random.NextDouble();
                int shift = Convert.ToInt32(Math.Floor(25 * flt));
                letter = Convert.ToChar(shift + 65);
                str_build.Append(letter);
            }
            return str_build.ToString();
        }
        public string GetLinkForgotPassword(ForgetPasswordInfo objForgetPasswordInfo)
        {
            EncryptionConfig objEncryptionConfig = GetEncryption();
            string encid = EncDecEngine.EncryptString(objForgetPasswordInfo.ForgotID.ToString(), objEncryptionConfig);
            string expiretime = EncDecEngine.EncryptString(objForgetPasswordInfo.ExpireTime.ToString(), objEncryptionConfig);
            string param = $"?fid={encid}&exp={expiretime}";
            return param;
        }
        public EncryptionConfig GetEncryption()
        {
            EncryptionConfig objEncryptionConfig = new GetAppSetting().GetEncryption();
            return objEncryptionConfig;
        }
        public string GetVerifyLink(Guid userID)
        {
            ForgetPasswordInfo forgetPasswordInfo = new();
            forgetPasswordInfo.ForgotID = userID;
            forgetPasswordInfo.ExpireTime = DateTime.UtcNow;
            string link ="/account/verifieduser"+ GetLinkForgotPassword(forgetPasswordInfo);
            return link;

        }
        public Guid GetForgotID(ResetPasswordLinkInfo objResetPasswordLink)
        {
            EncryptionConfig objEncryptionConfig = GetEncryption();
            Guid forgortID = Guid.Empty;
            bool isExipred = true;
            string decid = EncDecEngine.DecryptString(objResetPasswordLink.Fid, objEncryptionConfig);
            string expirettime = EncDecEngine.DecryptString(objResetPasswordLink.Exp, objEncryptionConfig);
            if (!string.IsNullOrEmpty(expirettime))
            {
                DateTime dt = DateTime.Parse(expirettime);
                if (dt.AddHours(3) > DateTime.UtcNow)
                {
                    isExipred = false;
                }
            }
            if (!string.IsNullOrEmpty(decid) && !isExipred)
            {
                forgortID = Guid.Parse(decid);
            }
            return forgortID;


        }
    }
}
