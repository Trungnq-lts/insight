namespace CMS.Core.Interfaces.Services
{
    interface IUserManager
    {
        //Task<ServiceResult> AccessFailedAsync(TUser user);
        //Task<ServiceResult> AddClaimAsync(TUser user, Claim claim);
        //Task<ServiceResult> AddClaimsAsync(TUser user, IEnumerable<Claim> claims);

        ////Task<ServiceResult> AddLoginAsync(TUser user, UserLoginInfo login);

        //Task<ServiceResult> AddPasswordAsync(TUser user, string password);
        //Task<ServiceResult> AddToRoleAsync(TUser user, string role);
        //Task<ServiceResult> AddToRolesAsync(TUser user, IEnumerable<string> roles);
        ////
        //// Summary:
        ////     Updates a users emails if the specified email change token is valid for the user.
        ////
        //// Parameters:
        ////   user:
        ////     The user whose email should be updated.
        ////
        ////   newEmail:
        ////     The new email address.
        ////
        ////   token:
        ////     The change email token to be verified.
        ////
        //// Returns:
        ////     The System.Threading.Tasks.Task that represents the asynchronous operation, containing
        ////     the Microsoft.AspNetCore.Identity.ServiceResult of the operation.
        //Task<ServiceResult> ChangeEmailAsync(TUser user, string newEmail, string token);
        ////
        //// Summary:
        ////     Changes a user's password after confirming the specified currentPassword is correct,
        ////     as an asynchronous operation.
        ////
        //// Parameters:
        ////   user:
        ////     The user whose password should be set.
        ////
        ////   currentPassword:
        ////     The current password to validate before changing.
        ////
        ////   newPassword:
        ////     The new password to set for the specified user.
        ////
        //// Returns:
        ////     The System.Threading.Tasks.Task that represents the asynchronous operation, containing
        ////     the Microsoft.AspNetCore.Identity.ServiceResult of the operation.
        //Task<ServiceResult> ChangePasswordAsync(TUser user, string currentPassword, string newPassword);
        ////
        //// Summary:
        ////     Sets the phone number for the specified user if the specified change token is
        ////     valid.
        ////
        //// Parameters:
        ////   user:
        ////     The user whose phone number to set.
        ////
        ////   phoneNumber:
        ////     The phone number to set.
        ////
        ////   token:
        ////     The phone number confirmation token to validate.
        ////
        //// Returns:
        ////     The System.Threading.Tasks.Task that represents the asynchronous operation, containing
        ////     the Microsoft.AspNetCore.Identity.ServiceResult of the operation.
        //Task<ServiceResult> ChangePhoneNumberAsync(TUser user, string phoneNumber, string token);
        ////
        //// Summary:
        ////     Returns a flag indicating whether the given password is valid for the specified
        ////     user.
        ////
        //// Parameters:
        ////   user:
        ////     The user whose password should be validated.
        ////
        ////   password:
        ////     The password to validate
        ////
        //// Returns:
        ////     The System.Threading.Tasks.Task that represents the asynchronous operation, containing
        ////     true if the specified password matches the one store for the user, otherwise
        ////     false.
        //Task<bool> CheckPasswordAsync(TUser user, string password);
        ////
        //// Summary:
        ////     Validates that an email confirmation token matches the specified user.
        ////
        //// Parameters:
        ////   user:
        ////     The user to validate the token against.
        ////
        ////   token:
        ////     The email confirmation token to validate.
        ////
        //// Returns:
        ////     The System.Threading.Tasks.Task that represents the asynchronous operation, containing
        ////     the Microsoft.AspNetCore.Identity.ServiceResult of the operation.
        //Task<ServiceResult> ConfirmEmailAsync(TUser user, string token);
        ////
        //// Summary:
        ////     Returns how many recovery code are still valid for a user.
        ////
        //// Parameters:
        ////   user:
        ////     The user.
        ////
        //// Returns:
        ////     How many recovery code are still valid for a user.
        //Task<int> CountRecoveryCodesAsync(TUser user);
        ////
        //// Summary:
        ////     Creates the specified user in the backing store with no password, as an asynchronous
        ////     operation.
        ////
        //// Parameters:
        ////   user:
        ////     The user to create.
        ////
        //// Returns:
        ////     The System.Threading.Tasks.Task that represents the asynchronous operation, containing
        ////     the Microsoft.AspNetCore.Identity.ServiceResult of the operation.
        //Task<ServiceResult> CreateAsync(TUser user);
        ////
        //// Summary:
        ////     Creates the specified user in the backing store with given password, as an asynchronous
        ////     operation.
        ////
        //// Parameters:
        ////   user:
        ////     The user to create.
        ////
        ////   password:
        ////     The password for the user to hash and store.
        ////
        //// Returns:
        ////     The System.Threading.Tasks.Task that represents the asynchronous operation, containing
        ////     the Microsoft.AspNetCore.Identity.ServiceResult of the operation.
        //Task<ServiceResult> CreateAsync(TUser user, string password);
        ////
        //// Summary:
        ////     Creates bytes to use as a security token from the user's security stamp.
        ////
        //// Parameters:
        ////   user:
        ////     The user.
        ////
        //// Returns:
        ////     The security token bytes.
        //Task<byte[]> CreateSecurityTokenAsync(TUser user);
        ////
        //// Summary:
        ////     Deletes the specified user from the backing store.
        ////
        //// Parameters:
        ////   user:
        ////     The user to delete.
        ////
        //// Returns:
        ////     The System.Threading.Tasks.Task that represents the asynchronous operation, containing
        ////     the Microsoft.AspNetCore.Identity.ServiceResult of the operation.
        //Task<ServiceResult> DeleteAsync(TUser user);
        ////
        //// Summary:
        ////     Gets the user, if any, associated with the normalized value of the specified
        ////     email address. Note: Its recommended that identityOptions.User.RequireUniqueEmail
        ////     be set to true when using this method, otherwise the store may throw if there
        ////     are users with duplicate emails.
        ////
        //// Parameters:
        ////   email:
        ////     The email address to return the user for.
        ////
        //// Returns:
        ////     The task object containing the results of the asynchronous lookup operation,
        ////     the user, if any, associated with a normalized value of the specified email address.
        //Task<TUser> FindByEmailAsync(string email);
        ////
        //// Summary:
        ////     Finds and returns a user, if any, who has the specified userId.
        ////
        //// Parameters:
        ////   userId:
        ////     The user ID to search for.
        ////
        //// Returns:
        ////     The System.Threading.Tasks.Task that represents the asynchronous operation, containing
        ////     the user matching the specified userId if it exists.
        //Task<TUser> FindByIdAsync(string userId);
        ////
        //// Summary:
        ////     Retrieves the user associated with the specified external login provider and
        ////     login provider key.
        ////
        //// Parameters:
        ////   loginProvider:
        ////     The login provider who provided the providerKey.
        ////
        ////   providerKey:
        ////     The key provided by the loginProvider to identify a user.
        ////
        //// Returns:
        ////     The System.Threading.Tasks.Task for the asynchronous operation, containing the
        ////     user, if any which matched the specified login provider and key.
        //Task<TUser> FindByLoginAsync(string loginProvider, string providerKey);
        ////
        //// Summary:
        ////     Finds and returns a user, if any, who has the specified user name.
        ////
        //// Parameters:
        ////   userName:
        ////     The user name to search for.
        ////
        //// Returns:
        ////     The System.Threading.Tasks.Task that represents the asynchronous operation, containing
        ////     the user matching the specified userName if it exists.
        //Task<TUser> FindByNameAsync(string userName);
        ////
        //// Summary:
        ////     Generates an email change token for the specified user.
        ////
        //// Parameters:
        ////   user:
        ////     The user to generate an email change token for.
        ////
        ////   newEmail:
        ////     The new email address.
        ////
        //// Returns:
        ////     The System.Threading.Tasks.Task that represents the asynchronous operation, an
        ////     email change token.
        //Task<string> GenerateChangeEmailTokenAsync(TUser user, string newEmail);
        ////
        //// Summary:
        ////     Generates a telephone number change token for the specified user.
        ////
        //// Parameters:
        ////   user:
        ////     The user to generate a telephone number token for.
        ////
        ////   phoneNumber:
        ////     The new phone number the validation token should be sent to.
        ////
        //// Returns:
        ////     The System.Threading.Tasks.Task that represents the asynchronous operation, containing
        ////     the telephone change number token.
        //Task<string> GenerateChangePhoneNumberTokenAsync(TUser user, string phoneNumber);
        ////
        //// Summary:
        ////     Generates a value suitable for use in concurrency tracking.
        ////
        //// Parameters:
        ////   user:
        ////     The user to generate the stamp for.
        ////
        //// Returns:
        ////     The System.Threading.Tasks.Task that represents the asynchronous operation, containing
        ////     the security stamp for the specified user.
        //Task<string> GenerateConcurrencyStampAsync(TUser user);
        ////
        //// Summary:
        ////     Generates an email confirmation token for the specified user.
        ////
        //// Parameters:
        ////   user:
        ////     The user to generate an email confirmation token for.
        ////
        //// Returns:
        ////     The System.Threading.Tasks.Task that represents the asynchronous operation, an
        ////     email confirmation token.
        //Task<string> GenerateEmailConfirmationTokenAsync(TUser user);
        ////
        //// Summary:
        ////     Generates a new base32 encoded 160-bit security secret (size of SHA1 hash).
        ////
        //// Returns:
        ////     The new security secret.
        //string GenerateNewAuthenticatorKey();
        ////
        //// Summary:
        ////     Generates recovery codes for the user, this invalidates any previous recovery
        ////     codes for the user.
        ////
        //// Parameters:
        ////   user:
        ////     The user to generate recovery codes for.
        ////
        ////   number:
        ////     The number of codes to generate.
        ////
        //// Returns:
        ////     The new recovery codes for the user. Note: there may be less than number returned,
        ////     as duplicates will be removed.
        //Task<IEnumerable<string>> GenerateNewTwoFactorRecoveryCodesAsync(TUser user, int number);
        ////
        //// Summary:
        ////     Generates a password reset token for the specified user, using the configured
        ////     password reset token provider.
        ////
        //// Parameters:
        ////   user:
        ////     The user to generate a password reset token for.
        ////
        //// Returns:
        ////     The System.Threading.Tasks.Task that represents the asynchronous operation, containing
        ////     a password reset token for the specified user.
        //Task<string> GeneratePasswordResetTokenAsync(TUser user);
        ////
        //// Summary:
        ////     Gets a two factor authentication token for the specified user.
        ////
        //// Parameters:
        ////   user:
        ////     The user the token is for.
        ////
        ////   tokenProvider:
        ////     The provider which will generate the token.
        ////
        //// Returns:
        ////     The System.Threading.Tasks.Task that represents result of the asynchronous operation,
        ////     a two factor authentication token for the user.
        //Task<string> GenerateTwoFactorTokenAsync(TUser user, string tokenProvider);
        ////
        //// Summary:
        ////     Generates a token for the given user and purpose.
        ////
        //// Parameters:
        ////   purpose:
        ////     The purpose the token will be for.
        ////
        ////   user:
        ////     The user the token will be for.
        ////
        ////   tokenProvider:
        ////     The provider which will generate the token.
        ////
        //// Returns:
        ////     The System.Threading.Tasks.Task that represents result of the asynchronous operation,
        ////     a token for the given user and purpose.
        //Task<string> GenerateUserTokenAsync(TUser user, string tokenProvider, string purpose);
        ////
        //// Summary:
        ////     Retrieves the current number of failed accesses for the given user.
        ////
        //// Parameters:
        ////   user:
        ////     The user whose access failed count should be retrieved for.
        ////
        //// Returns:
        ////     The System.Threading.Tasks.Task that contains the result the asynchronous operation,
        ////     the current failed access count for the user.
        //Task<int> GetAccessFailedCountAsync(TUser user);
        ////
        //// Summary:
        ////     Returns an authentication token for a user.
        ////
        //// Parameters:
        ////   user:
        ////
        ////   loginProvider:
        ////     The authentication scheme for the provider the token is associated with.
        ////
        ////   tokenName:
        ////     The name of the token.
        ////
        //// Returns:
        ////     The authentication token for a user
        //Task<string> GetAuthenticationTokenAsync(TUser user, string loginProvider, string tokenName);
        ////
        //// Summary:
        ////     Returns the authenticator key for the user.
        ////
        //// Parameters:
        ////   user:
        ////     The user.
        ////
        //// Returns:
        ////     The authenticator key
        //Task<string> GetAuthenticatorKeyAsync(TUser user);
        ////
        //// Summary:
        ////     Gets a list of System.Security.Claims.Claims to be belonging to the specified
        ////     user as an asynchronous operation.
        ////
        //// Parameters:
        ////   user:
        ////     The user whose claims to retrieve.
        ////
        //// Returns:
        ////     A System.Threading.Tasks.Task`1 that represents the result of the asynchronous
        ////     query, a list of System.Security.Claims.Claims.
        //Task<IList<Claim>> GetClaimsAsync(TUser user);
        ////
        //// Summary:
        ////     Gets the email address for the specified user.
        ////
        //// Parameters:
        ////   user:
        ////     The user whose email should be returned.
        ////
        //// Returns:
        ////     The task object containing the results of the asynchronous operation, the email
        ////     address for the specified user.
        //Task<string> GetEmailAsync(TUser user);
        ////
        //// Summary:
        ////     Retrieves a flag indicating whether user lockout can be enabled for the specified
        ////     user.
        ////
        //// Parameters:
        ////   user:
        ////     The user whose ability to be locked out should be returned.
        ////
        //// Returns:
        ////     The System.Threading.Tasks.Task that represents the asynchronous operation, true
        ////     if a user can be locked out, otherwise false.
        //Task<bool> GetLockoutEnabledAsync(TUser user);
        ////
        //// Summary:
        ////     Gets the last System.DateTimeOffset a user's last lockout expired, if any. A
        ////     time value in the past indicates a user is not currently locked out.
        ////
        //// Parameters:
        ////   user:
        ////     The user whose lockout date should be retrieved.
        ////
        //// Returns:
        ////     A System.Threading.Tasks.Task`1 that represents the lookup, a System.DateTimeOffset
        ////     containing the last time a user's lockout expired, if any.
        //Task<DateTimeOffset?> GetLockoutEndDateAsync(TUser user);
        ////
        //// Summary:
        ////     Retrieves the associated logins for the specified .
        ////
        //// Parameters:
        ////   user:
        ////     The user whose associated logins to retrieve.
        ////
        //// Returns:
        ////     The System.Threading.Tasks.Task for the asynchronous operation, containing a
        ////     list of Microsoft.AspNetCore.Identity.UserLoginInfo for the specified user, if
        ////     any.
        ////Task<IList<UserLoginInfo>> GetLoginsAsync(TUser user);
        ////
        //// Summary:
        ////     Gets the telephone number, if any, for the specified user.
        ////
        //// Parameters:
        ////   user:
        ////     The user whose telephone number should be retrieved.
        ////
        //// Returns:
        ////     The System.Threading.Tasks.Task that represents the asynchronous operation, containing
        ////     the user's telephone number, if any.
        //Task<string> GetPhoneNumberAsync(TUser user);
        ////
        //// Summary:
        ////     Gets a list of role names the specified user belongs to.
        ////
        //// Parameters:
        ////   user:
        ////     The user whose role names to retrieve.
        ////
        //// Returns:
        ////     The System.Threading.Tasks.Task that represents the asynchronous operation, containing
        ////     a list of role names.
        //Task<IList<string>> GetRolesAsync(TUser user);
        ////
        //// Summary:
        ////     Get the security stamp for the specified user.
        ////
        //// Parameters:
        ////   user:
        ////     The user whose security stamp should be set.
        ////
        //// Returns:
        ////     The System.Threading.Tasks.Task that represents the asynchronous operation, containing
        ////     the security stamp for the specified user.
        //Task<string> GetSecurityStampAsync(TUser user);
        ////
        //// Summary:
        ////     Returns a flag indicating whether the specified user has two factor authentication
        ////     enabled or not, as an asynchronous operation.
        ////
        //// Parameters:
        ////   user:
        ////     The user whose two factor authentication enabled status should be retrieved.
        ////
        //// Returns:
        ////     The System.Threading.Tasks.Task that represents the asynchronous operation, true
        ////     if the specified user  has two factor authentication enabled, otherwise false.
        //Task<bool> GetTwoFactorEnabledAsync(TUser user);
        ////
        //// Summary:
        ////     Returns the user corresponding to the IdentityOptions.ClaimsIdentity.UserIdClaimType
        ////     claim in the principal or null.
        ////
        //// Parameters:
        ////   principal:
        ////     The principal which contains the user id claim.
        ////
        //// Returns:
        ////     The user corresponding to the IdentityOptions.ClaimsIdentity.UserIdClaimType
        ////     claim in the principal or null
        //Task<TUser> GetUserAsync(ClaimsPrincipal principal);
        ////
        //// Summary:
        ////     Returns the User ID claim value if present otherwise returns null.
        ////
        //// Parameters:
        ////   principal:
        ////     The System.Security.Claims.ClaimsPrincipal instance.
        ////
        //// Returns:
        ////     The User ID claim value, or null if the claim is not present.
        ////
        //// Remarks:
        ////     The User ID claim is identified by System.Security.Claims.ClaimTypes.NameIdentifier.
        //string GetUserId(ClaimsPrincipal principal);
        ////
        //// Summary:
        ////     Gets the user identifier for the specified user.
        ////
        //// Parameters:
        ////   user:
        ////     The user whose identifier should be retrieved.
        ////
        //// Returns:
        ////     The System.Threading.Tasks.Task that represents the asynchronous operation, containing
        ////     the identifier for the specified user.
        //Task<string> GetUserIdAsync(TUser user);
        ////
        //// Summary:
        ////     Returns the Name claim value if present otherwise returns null.
        ////
        //// Parameters:
        ////   principal:
        ////     The System.Security.Claims.ClaimsPrincipal instance.
        ////
        //// Returns:
        ////     The Name claim value, or null if the claim is not present.
        ////
        //// Remarks:
        ////     The Name claim is identified by System.Security.Claims.ClaimsIdentity.DefaultNameClaimType.
        //string GetUserName(ClaimsPrincipal principal);
        ////
        //// Summary:
        ////     Gets the user name for the specified user.
        ////
        //// Parameters:
        ////   user:
        ////     The user whose name should be retrieved.
        ////
        //// Returns:
        ////     The System.Threading.Tasks.Task that represents the asynchronous operation, containing
        ////     the name for the specified user.
        //Task<string> GetUserNameAsync(TUser user);
        ////
        //// Summary:
        ////     Returns a list of users from the user store who have the specified claim.
        ////
        //// Parameters:
        ////   claim:
        ////     The claim to look for.
        ////
        //// Returns:
        ////     A System.Threading.Tasks.Task`1 that represents the result of the asynchronous
        ////     query, a list of TUsers who have the specified claim.
        //Task<IList<TUser>> GetUsersForClaimAsync(Claim claim);
        ////
        //// Summary:
        ////     Returns a list of users from the user store who are members of the specified
        ////     roleName.
        ////
        //// Parameters:
        ////   roleName:
        ////     The name of the role whose users should be returned.
        ////
        //// Returns:
        ////     A System.Threading.Tasks.Task`1 that represents the result of the asynchronous
        ////     query, a list of TUsers who are members of the specified role.
        //Task<IList<TUser>> GetUsersInRoleAsync(string roleName);
        ////
        //// Summary:
        ////     Gets a list of valid two factor token providers for the specified user, as an
        ////     asynchronous operation.
        ////
        //// Parameters:
        ////   user:
        ////     The user the whose two factor authentication providers will be returned.
        ////
        //// Returns:
        ////     The System.Threading.Tasks.Task that represents result of the asynchronous operation,
        ////     a list of two factor authentication providers for the specified user.
        //Task<IList<string>> GetValidTwoFactorProvidersAsync(TUser user);
        ////
        //// Summary:
        ////     Gets a flag indicating whether the specified user has a password.
        ////
        //// Parameters:
        ////   user:
        ////     The user to return a flag for, indicating whether they have a password or not.
        ////
        //// Returns:
        ////     The System.Threading.Tasks.Task that represents the asynchronous operation, returning
        ////     true if the specified user has a password otherwise false.
        //Task<bool> HasPasswordAsync(TUser user);
        ////
        //// Summary:
        ////     Gets a flag indicating whether the email address for the specified user has been
        ////     verified, true if the email address is verified otherwise false.
        ////
        //// Parameters:
        ////   user:
        ////     The user whose email confirmation status should be returned.
        ////
        //// Returns:
        ////     The task object containing the results of the asynchronous operation, a flag
        ////     indicating whether the email address for the specified user has been confirmed
        ////     or not.
        //Task<bool> IsEmailConfirmedAsync(TUser user);
        ////
        //// Summary:
        ////     Returns a flag indicating whether the specified user is a member of the given
        ////     named role.
        ////
        //// Parameters:
        ////   user:
        ////     The user whose role membership should be checked.
        ////
        ////   role:
        ////     The name of the role to be checked.
        ////
        //// Returns:
        ////     The System.Threading.Tasks.Task that represents the asynchronous operation, containing
        ////     a flag indicating whether the specified user is a member of the named role.
        //Task<bool> IsInRoleAsync(TUser user, string role);
        ////
        //// Summary:
        ////     Returns a flag indicating whether the specified user his locked out, as an asynchronous
        ////     operation.
        ////
        //// Parameters:
        ////   user:
        ////     The user whose locked out status should be retrieved.
        ////
        //// Returns:
        ////     The System.Threading.Tasks.Task that represents the asynchronous operation, true
        ////     if the specified user  is locked out, otherwise false.
        //Task<bool> IsLockedOutAsync(TUser user);
        ////
        //// Summary:
        ////     Gets a flag indicating whether the specified user's telephone number has been
        ////     confirmed.
        ////
        //// Parameters:
        ////   user:
        ////     The user to return a flag for, indicating whether their telephone number is confirmed.
        ////
        //// Returns:
        ////     The System.Threading.Tasks.Task that represents the asynchronous operation, returning
        ////     true if the specified user has a confirmed telephone number otherwise false.
        //Task<bool> IsPhoneNumberConfirmedAsync(TUser user);
        ////
        //// Summary:
        ////     Normalize email for consistent comparisons.
        ////
        //// Parameters:
        ////   email:
        ////     The email to normalize.
        ////
        //// Returns:
        ////     A normalized value representing the specified email.
        //string NormalizeEmail(string email);
        ////
        //// Summary:
        ////     Normalize user or role name for consistent comparisons.
        ////
        //// Parameters:
        ////   name:
        ////     The name to normalize.
        ////
        //// Returns:
        ////     A normalized value representing the specified name.
        //string NormalizeName(string name);
        ////
        //// Summary:
        ////     Returns whether a recovery code is valid for a user. Note: recovery codes are
        ////     only valid once, and will be invalid after use.
        ////
        //// Parameters:
        ////   user:
        ////     The user who owns the recovery code.
        ////
        ////   code:
        ////     The recovery code to use.
        ////
        //// Returns:
        ////     True if the recovery code was found for the user.
        //Task<ServiceResult> RedeemTwoFactorRecoveryCodeAsync(TUser user, string code);
        ////
        //// Summary:
        ////     Registers a token provider.
        ////
        //// Parameters:
        ////   providerName:
        ////     The name of the provider to register.
        ////
        ////   provider:
        ////     The provider to register.
        ////  void RegisterTokenProvider(string providerName, IUserTwoFactorTokenProvider<TUser> provider);
        ////
        //// Summary:
        ////     Remove an authentication token for a user.
        ////
        //// Parameters:
        ////   user:
        ////
        ////   loginProvider:
        ////     The authentication scheme for the provider the token is associated with.
        ////
        ////   tokenName:
        ////     The name of the token.
        ////
        //// Returns:
        ////     Whether a token was removed.
        //Task<ServiceResult> RemoveAuthenticationTokenAsync(TUser user, string loginProvider, string tokenName);
        ////
        //// Summary:
        ////     Removes the specified claim from the given user.
        ////
        //// Parameters:
        ////   user:
        ////     The user to remove the specified claim from.
        ////
        ////   claim:
        ////     The System.Security.Claims.Claim to remove.
        ////
        //// Returns:
        ////     The System.Threading.Tasks.Task that represents the asynchronous operation, containing
        ////     the Microsoft.AspNetCore.Identity.ServiceResult of the operation.
        //Task<ServiceResult> RemoveClaimAsync(TUser user, Claim claim);
        ////
        //// Summary:
        ////     Removes the specified claims from the given user.
        ////
        //// Parameters:
        ////   user:
        ////     The user to remove the specified claims from.
        ////
        ////   claims:
        ////     A collection of System.Security.Claims.Claims to remove.
        ////
        //// Returns:
        ////     The System.Threading.Tasks.Task that represents the asynchronous operation, containing
        ////     the Microsoft.AspNetCore.Identity.ServiceResult of the operation.
        //Task<ServiceResult> RemoveClaimsAsync(TUser user, IEnumerable<Claim> claims);
        ////
        //// Summary:
        ////     Removes the specified user from the named role.
        ////
        //// Parameters:
        ////   user:
        ////     The user to remove from the named role.
        ////
        ////   role:
        ////     The name of the role to remove the user from.
        ////
        //// Returns:
        ////     The System.Threading.Tasks.Task that represents the asynchronous operation, containing
        ////     the Microsoft.AspNetCore.Identity.ServiceResult of the operation.
        //Task<ServiceResult> RemoveFromRoleAsync(TUser user, string role);
        ////
        //// Summary:
        ////     Removes the specified user from the named roles.
        ////
        //// Parameters:
        ////   user:
        ////     The user to remove from the named roles.
        ////
        ////   roles:
        ////     The name of the roles to remove the user from.
        ////
        //// Returns:
        ////     The System.Threading.Tasks.Task that represents the asynchronous operation, containing
        ////     the Microsoft.AspNetCore.Identity.ServiceResult of the operation.
        //Task<ServiceResult> RemoveFromRolesAsync(TUser user, IEnumerable<string> roles);
        ////
        //// Summary:
        ////     Attempts to remove the provided external login information from the specified
        ////     user. and returns a flag indicating whether the removal succeed or not.
        ////
        //// Parameters:
        ////   user:
        ////     The user to remove the login information from.
        ////
        ////   loginProvider:
        ////     The login provide whose information should be removed.
        ////
        ////   providerKey:
        ////     The key given by the external login provider for the specified user.
        ////
        //// Returns:
        ////     The System.Threading.Tasks.Task that represents the asynchronous operation, containing
        ////     the Microsoft.AspNetCore.Identity.ServiceResult of the operation.
        //Task<ServiceResult> RemoveLoginAsync(TUser user, string loginProvider, string providerKey);
        ////
        //// Summary:
        ////     Removes a user's password.
        ////
        //// Parameters:
        ////   user:
        ////     The user whose password should be removed.
        ////
        //// Returns:
        ////     The System.Threading.Tasks.Task that represents the asynchronous operation, containing
        ////     the Microsoft.AspNetCore.Identity.ServiceResult of the operation.
        //Task<ServiceResult> RemovePasswordAsync(TUser user);
        ////
        //// Summary:
        ////     Replaces the given claim on the specified user with the newClaim
        ////
        //// Parameters:
        ////   user:
        ////     The user to replace the claim on.
        ////
        ////   claim:
        ////     The claim to replace.
        ////
        ////   newClaim:
        ////     The new claim to replace the existing claim with.
        ////
        //// Returns:
        ////     The System.Threading.Tasks.Task that represents the asynchronous operation, containing
        ////     the Microsoft.AspNetCore.Identity.ServiceResult of the operation.
        //Task<ServiceResult> ReplaceClaimAsync(TUser user, Claim claim, Claim newClaim);
        ////
        //// Summary:
        ////     Resets the access failed count for the specified user.
        ////
        //// Parameters:
        ////   user:
        ////     The user whose failed access count should be reset.
        ////
        //// Returns:
        ////     The System.Threading.Tasks.Task that represents the asynchronous operation, containing
        ////     the Microsoft.AspNetCore.Identity.ServiceResult of the operation.
        //Task<ServiceResult> ResetAccessFailedCountAsync(TUser user);
        ////
        //// Summary:
        ////     Resets the authenticator key for the user.
        ////
        //// Parameters:
        ////   user:
        ////     The user.
        ////
        //// Returns:
        ////     Whether the user was successfully updated.
        //Task<ServiceResult> ResetAuthenticatorKeyAsync(TUser user);
        ////
        //// Summary:
        ////     Resets the user's password to the specified newPassword after validating the
        ////     given password reset token.
        ////
        //// Parameters:
        ////   user:
        ////     The user whose password should be reset.
        ////
        ////   token:
        ////     The password reset token to verify.
        ////
        ////   newPassword:
        ////     The new password to set if reset token verification succeeds.
        ////
        //// Returns:
        ////     The System.Threading.Tasks.Task that represents the asynchronous operation, containing
        ////     the Microsoft.AspNetCore.Identity.ServiceResult of the operation.
        //Task<ServiceResult> ResetPasswordAsync(TUser user, string token, string newPassword);
        ////
        //// Summary:
        ////     Sets an authentication token for a user.
        ////
        //// Parameters:
        ////   user:
        ////
        ////   loginProvider:
        ////     The authentication scheme for the provider the token is associated with.
        ////
        ////   tokenName:
        ////     The name of the token.
        ////
        ////   tokenValue:
        ////     The value of the token.
        ////
        //// Returns:
        ////     Whether the user was successfully updated.
        //Task<ServiceResult> SetAuthenticationTokenAsync(TUser user, string loginProvider, string tokenName, string tokenValue);
        ////
        //// Summary:
        ////     Sets the email address for a user.
        ////
        //// Parameters:
        ////   user:
        ////     The user whose email should be set.
        ////
        ////   email:
        ////     The email to set.
        ////
        //// Returns:
        ////     The System.Threading.Tasks.Task that represents the asynchronous operation, containing
        ////     the Microsoft.AspNetCore.Identity.ServiceResult of the operation.
        //Task<ServiceResult> SetEmailAsync(TUser user, string email);
        ////
        //// Summary:
        ////     Sets a flag indicating whether the specified user is locked out, as an asynchronous
        ////     operation.
        ////
        //// Parameters:
        ////   user:
        ////     The user whose locked out status should be set.
        ////
        ////   enabled:
        ////     Flag indicating whether the user is locked out or not.
        ////
        //// Returns:
        ////     The System.Threading.Tasks.Task that represents the asynchronous operation, the
        ////     Microsoft.AspNetCore.Identity.ServiceResult of the operation
        //Task<ServiceResult> SetLockoutEnabledAsync(TUser user, bool enabled);
        ////
        //// Summary:
        ////     Locks out a user until the specified end date has passed. Setting a end date
        ////     in the past immediately unlocks a user.
        ////
        //// Parameters:
        ////   user:
        ////     The user whose lockout date should be set.
        ////
        ////   lockoutEnd:
        ////     The System.DateTimeOffset after which the user's lockout should end.
        ////
        //// Returns:
        ////     The System.Threading.Tasks.Task that represents the asynchronous operation, containing
        ////     the Microsoft.AspNetCore.Identity.ServiceResult of the operation.
        //Task<ServiceResult> SetLockoutEndDateAsync(TUser user, DateTimeOffset? lockoutEnd);
        ////
        //// Summary:
        ////     Sets the phone number for the specified user.
        ////
        //// Parameters:
        ////   user:
        ////     The user whose phone number to set.
        ////
        ////   phoneNumber:
        ////     The phone number to set.
        ////
        //// Returns:
        ////     The System.Threading.Tasks.Task that represents the asynchronous operation, containing
        ////     the Microsoft.AspNetCore.Identity.ServiceResult of the operation.
        //Task<ServiceResult> SetPhoneNumberAsync(TUser user, string phoneNumber);
        ////
        //// Summary:
        ////     Sets a flag indicating whether the specified user has two factor authentication
        ////     enabled or not, as an asynchronous operation.
        ////
        //// Parameters:
        ////   user:
        ////     The user whose two factor authentication enabled status should be set.
        ////
        ////   enabled:
        ////     A flag indicating whether the specified user has two factor authentication enabled.
        ////
        //// Returns:
        ////     The System.Threading.Tasks.Task that represents the asynchronous operation, the
        ////     Microsoft.AspNetCore.Identity.ServiceResult of the operation
        //Task<ServiceResult> SetTwoFactorEnabledAsync(TUser user, bool enabled);
        ////
        //// Summary:
        ////     Sets the given userName for the specified user.
        ////
        //// Parameters:
        ////   user:
        ////     The user whose name should be set.
        ////
        ////   userName:
        ////     The user name to set.
        ////
        //// Returns:
        ////     The System.Threading.Tasks.Task that represents the asynchronous operation.
        //Task<ServiceResult> SetUserNameAsync(TUser user, string userName);
        ////
        //// Summary:
        ////     Updates the specified user in the backing store.
        ////
        //// Parameters:
        ////   user:
        ////     The user to update.
        ////
        //// Returns:
        ////     The System.Threading.Tasks.Task that represents the asynchronous operation, containing
        ////     the Microsoft.AspNetCore.Identity.ServiceResult of the operation.
        //Task<ServiceResult> UpdateAsync(TUser user);
        ////
        //// Summary:
        ////     Updates the normalized email for the specified user.
        ////
        //// Parameters:
        ////   user:
        ////     The user whose email address should be normalized and updated.
        ////
        //// Returns:
        ////     The task object representing the asynchronous operation.
        //Task UpdateNormalizedEmailAsync(TUser user);
        ////
        //// Summary:
        ////     Updates the normalized user name for the specified user.
        ////
        //// Parameters:
        ////   user:
        ////     The user whose user name should be normalized and updated.
        ////
        //// Returns:
        ////     The System.Threading.Tasks.Task that represents the asynchronous operation.
        //Task UpdateNormalizedUserNameAsync(TUser user);
        ////
        //// Summary:
        ////     Regenerates the security stamp for the specified user.
        ////
        //// Parameters:
        ////   user:
        ////     The user whose security stamp should be regenerated.
        ////
        //// Returns:
        ////     The System.Threading.Tasks.Task that represents the asynchronous operation, containing
        ////     the Microsoft.AspNetCore.Identity.ServiceResult of the operation.
        ////
        //// Remarks:
        ////     Regenerating a security stamp will sign out any saved login for the user.
        //Task<ServiceResult> UpdateSecurityStampAsync(TUser user);
        ////
        //// Summary:
        ////     Returns a flag indicating whether the specified user's phone number change verification
        ////     token is valid for the given phoneNumber.
        ////
        //// Parameters:
        ////   user:
        ////     The user to validate the token against.
        ////
        ////   token:
        ////     The telephone number change token to validate.
        ////
        ////   phoneNumber:
        ////     The telephone number the token was generated for.
        ////
        //// Returns:
        ////     The System.Threading.Tasks.Task that represents the asynchronous operation, returning
        ////     true if the token is valid, otherwise false.
        //Task<bool> VerifyChangePhoneNumberTokenAsync(TUser user, string token, string phoneNumber);
        ////
        //// Summary:
        ////     Verifies the specified two factor authentication token against the user.
        ////
        //// Parameters:
        ////   user:
        ////     The user the token is supposed to be for.
        ////
        ////   tokenProvider:
        ////     The provider which will verify the token.
        ////
        ////   token:
        ////     The token to verify.
        ////
        //// Returns:
        ////     The System.Threading.Tasks.Task that represents result of the asynchronous operation,
        ////     true if the token is valid, otherwise false.
        //Task<bool> VerifyTwoFactorTokenAsync(TUser user, string tokenProvider, string token);
        ////
        //// Summary:
        ////     Returns a flag indicating whether the specified token is valid for the given
        ////     user and purpose.
        ////
        //// Parameters:
        ////   user:
        ////     The user to validate the token against.
        ////
        ////   tokenProvider:
        ////     The token provider used to generate the token.
        ////
        ////   purpose:
        ////     The purpose the token should be generated for.
        ////
        ////   token:
        ////     The token to validate
        ////
        //// Returns:
        ////     The System.Threading.Tasks.Task that represents the asynchronous operation, returning
        ////     true if the token is valid, otherwise false.
        //Task<bool> VerifyUserTokenAsync(TUser user, string tokenProvider, string purpose, string token);
        ////
        //// Summary:
        ////     Generate a new recovery code.
        //string CreateTwoFactorRecoveryCode();
        ////
        //// Summary:
        ////     Updates a user's password hash.
        ////
        //// Parameters:
        ////   user:
        ////     The user.
        ////
        ////   newPassword:
        ////     The new password.
        ////
        ////   validatePassword:
        ////     Whether to validate the password.
        ////
        //// Returns:
        ////     Whether the password has was successfully updated.
        //Task<ServiceResult> UpdatePasswordHash(TUser user, string newPassword, bool validatePassword);
        ////
        //// Summary:
        ////     Called to update the user after validating and updating the normalized email/user
        ////     name.
        ////
        //// Parameters:
        ////   user:
        ////     The user.
        ////
        //// Returns:
        ////     Whether the operation was successful.
        //Task<ServiceResult> UpdateUserAsync(TUser user);
        ////
        //// Summary:
        ////     Should return Microsoft.AspNetCore.Identity.ServiceResult.Success if validation
        ////     is successful. This is called before updating the password hash.
        ////
        //// Parameters:
        ////   user:
        ////     The user.
        ////
        ////   password:
        ////     The password.
        ////
        //// Returns:
        ////     A Microsoft.AspNetCore.Identity.ServiceResult representing whether validation
        ////     was successful.
        //Task<ServiceResult> ValidatePasswordAsync(TUser user, string password);
        ////
        //// Summary:
        ////     Should return Microsoft.AspNetCore.Identity.ServiceResult.Success if validation
        ////     is successful. This is called before saving the user via Create or Update.
        ////
        //// Parameters:
        ////   user:
        ////     The user
        ////
        //// Returns:
        ////     A Microsoft.AspNetCore.Identity.ServiceResult representing whether validation
        ////     was successful.
        //protected Task<ServiceResult> ValidateUserAsync(TUser user);
        ////
        //// Summary:
        ////     Returns a Microsoft.AspNetCore.Identity.PasswordVerificationResult indicating
        ////     the result of a password hash comparison.
        ////
        //// Parameters:
        ////   store:
        ////     The store containing a user's password.
        ////
        ////   user:
        ////     The user whose password should be verified.
        ////
        ////   password:
        ////     The password to verify.
        ////
        //// Returns:
        ////     The System.Threading.Tasks.Task that represents the asynchronous operation, containing
        ////     the Microsoft.AspNetCore.Identity.PasswordVerificationResult of the operation.
        ////Task<PasswordVerificationResult> VerifyPasswordAsync(IUserPasswordStore<TUser> store, TUser user, string password);
    }
}
