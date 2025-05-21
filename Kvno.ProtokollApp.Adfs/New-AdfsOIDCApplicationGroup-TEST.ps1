# Name of the Application Group
$Name = 'KVNO ProtokollApp Application Group'
# Identifier of the Application Group
$Identifier = (New-Guid).Guid
# Description of the Application Group
$Description = 'OIDC Application Group KVNO ProtokollApp'

$ApiAppID = 'https://Kvno.ProtokollApp.WebApi'
$NativeClientAppID = 'https://Kvno.ProtokollApp.Native'

$AllowedCallers = @($NativeClientAppID)
$NativeClientAppRedirectUri = @('https://localhost:44348/signin-oidc', 'https://localhost:7099/signin-oidc', 'https://t-ProtokollApp/signin-oidc', 'https://t-ProtokollApp.kvno.ad/signin-oidc')

# Global API Application Access Control Policy
$ApiAppAccessControlPolicy =  (Get-AdfsAccessControlPolicy -Identifier 'PermitEveryone').Name

# Global Web API Application Issuance Transform Rules (Claims)
$ApiAppIssuanceTransformRules = @'
@RuleTemplate = "LdapClaims"
@RuleName = "LDAP user attributes"
c:[Type == "http://schemas.microsoft.com/ws/2008/06/identity/claims/windowsaccountname", Issuer == "AD AUTHORITY"]
 => issue(store = "Active Directory", types = ("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress", "HomePhone", "http://schemas.microsoft.com/ws/2008/06/identity/claims/role", "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/upn", "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name", "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/givenname", "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/surname"), query = ";mail,telephoneNumber,tokenGroups,userPrincipalName,displayName,givenName,sn;{0}", param = c.Value);
'@

# Global Web API Token Lifetime
$ApiAppTokenLifetime = 30

# Check for exisiting Group
$ExistingGroup = Get-AdfsApplicationGroup -Name $Name
if ($ExistingGroup -ne $null) {
   Remove-AdfsApplicationGroup -TargetName $Name
}

# Create the Application Group and all Applications belonging to it
$ApplicationGroupParams = @{
    Name                       = $Name
    ApplicationGroupIdentifier = $Identifier
    Description                = $Description
    PassThru                   = $true
}
$ApplicationGroup = New-AdfsApplicationGroup @ApplicationGroupParams

# Native Client Application (Create New)
$NativeClientAppParams = @{
    ApplicationGroupIdentifier = $ApplicationGroup.ApplicationGroupIdentifier
    Name                       = $NativeClientAppID
    Identifier                 = $NativeClientAppID
    RedirectUri                = $NativeClientAppRedirectUri
}
$NativeClientApp = Add-AdfsNativeClientApplication @NativeClientAppParams

# WebApi Application (Create New)
$ApiAppParams = @{
    ApplicationGroupIdentifier = $ApplicationGroup.ApplicationGroupIdentifier
    Name                       = $ApiAppID
    Identifier                 = ($ApiAppID, $NativeClientAppID)
    AccessControlPolicyName    = $ApiAppAccessControlPolicy
    IssuanceTransformRules     = $ApiAppIssuanceTransformRules
    TokenLifetime              = $ApiAppTokenLifetime
    PassThru                   = $true
}
$ApiApp = Add-AdfsWebApiApplication @ApiAppParams

# Grant OpenID Connect authorization, email and profile permissions on the Backend Web API Application to the Server Application
foreach ($ClientRoleIdentifier in $AllowedCallers) {
    $BackendApiAppPermissionParams = @{
        ClientRoleIdentifier = $ClientRoleIdentifier
        ServerRoleIdentifier = $ApiApp.Identifier[0]
        ScopeNames           = 'openid'
    }
    Grant-AdfsApplicationPermission @BackendApiAppPermissionParams
}

$ApplicationGroup = Get-AdfsApplicationGroup -ApplicationGroupIdentifier $ApplicationGroup.ApplicationGroupIdentifier

return $ApplicationGroup
