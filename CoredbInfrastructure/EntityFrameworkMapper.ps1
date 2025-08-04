#---------------------------------------------------
#------------ Set Variables ------------------------
$DB_HOST = "10.5.81.142\DESARROLLO"
$DB_NAME = "SI_BDDesarrollo23"
$DB_TABLES = "--table SI_FinUsuario --table SI_FinPerfilByUsuario --table SI_FinPerfil --table SI_FinAgenciaByUsuario --table SI_FinAgenciaGeolocalizacion --table SI_FinAgencia --table SI_FinZonaAgencia --table SI_FinZona"
#---------------------------------------------------
#---------------------------------------------------
Write-Host "> DB Server: ",$DB_HOST
Write-Host "> DB Name: ",$DB_NAME
$DB_USER = Read-Host -Prompt "> DB User"
$DB_PASSWD = Read-Host -AsSecureString -Prompt "> Passwd for '$DB_USER'"
$plainPassword = [System.Runtime.InteropServices.Marshal]::PtrToStringAuto([System.Runtime.InteropServices.Marshal]::SecureStringToBSTR($DB_PASSWD))
$connectionString = @"
Server=$DB_HOST; Database=$DB_NAME; User=$DB_USER; Password=$plainPassword;TrustServerCertificate=True
"@
$command = "dotnet ef dbcontext scaffold '$connectionString' Microsoft.EntityFrameworkCore.SqlServer -o Collections/Tables -c 'EntityFrameworkContext' $DB_TABLES -f"
Write-Host "> Mapeando Base de Datos (Code First)..."
Invoke-Expression $command
Write-Host "> Ejecución terminado..."