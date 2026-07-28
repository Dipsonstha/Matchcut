using CommonServices.Password;
using LogicLayes.DataProvider;
using ModelEntities.CommonEntities;
using ModelEntities.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayes.BusinessController
{
    public class BAccountController
    {

        public async Task<AfterUserLogin> Login(LoginInfo objLoginfo)
        {
            AfterUserLogin objAfterUserLogin = await new AccountDataProvider().GetUserInfo(objLoginfo);
            if (objAfterUserLogin == null)
            {
                return null;
            }
            else if (objAfterUserLogin.UserStatusID == 3)
            {
                objAfterUserLogin.Message = "Your are blocked";
                return objAfterUserLogin;
            }
            else if (objLoginfo.IsExtranalLogin)
            {
                return objAfterUserLogin;
            }
            else if (objAfterUserLogin.UserStatusID == 2)
            {
                objAfterUserLogin.Message = "Your are not Verified";
                return objAfterUserLogin;

            }
            
            string Password = new PasswordService().PasswordHash(objLoginfo.Password, objAfterUserLogin.PasswordFormat, objAfterUserLogin.PasswordSalt);
            if (string.Equals(Password, objAfterUserLogin.Password))
            {
                return objAfterUserLogin;
            }
            return null;
        }
        public async Task<ResetPasswordInfo> ForgotPasswordAsync(ResetPasswordLinkInfo objResetPasswordLink)
        {
            Guid forgotId = new PasswordService().GetForgotID(objResetPasswordLink);
            CommonInfo objCommonInfo = await new AccountDataProvider().GetUserIDByForgotIDAsync(forgotId);
            if(objCommonInfo==null) { return null; }
            ResetPasswordInfo objResetPassword = new ResetPasswordInfo();
            objResetPassword.UserID = objCommonInfo.UserID;
            return objResetPassword;

        }
        public async Task ResetUserPasswordAsync(ResetPasswordInfo objResetPasswordInfo)
        {

            PasswordService objPasswordService = new PasswordService();
            objResetPasswordInfo.PasswordFormat = objPasswordService.NewPasswordFormat();
            objResetPasswordInfo.PasswordSalt = objPasswordService.PasswordSalt();

            objResetPasswordInfo.NewPassword = objPasswordService.PasswordHash
                (objResetPasswordInfo.NewPassword,
                objResetPasswordInfo.PasswordFormat,
                objResetPasswordInfo.PasswordSalt);
            objResetPasswordInfo.UpdatedBy = objResetPasswordInfo.UserID;
            await new AccountDataProvider().ResetUserPasswordAsync(objResetPasswordInfo);
        }
    }
}
