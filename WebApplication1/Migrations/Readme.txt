delete the numbered migration

Add-Migration "Initial Migration"


Add-Migration "Initial Migration" -Context SpreeXpDbContext

Update-Database -Context "SpreeXpAuthDbContext"
Update-Database -Context "SpreeXpDbContext"
Update-Database

--- To Cleanup 
Delete DB _EFMigration* 
Delete Migration files in theis folder including snapshot


--- PG issue
SHOW search_path;
ALTER USER postgres SET search_path TO public;


ToDo:
Define the DB code first parameter specific types and string sizes etc
Check the FK are created properly
Customise DB Creation specifick PK FK names 
Check ID PK Serialization (increment id)

PostG Script for users connection strings, define DB names users schemas
DI
Configuration Manager
Refactor code to classes with layers
Salt password
JTW Manager to extract user details
Move Controller logic to Services


Keys
2+1d8X5XovdCGfttmr5ESHuXvLBTO+7CRzbHtxsBstBl46AWrIbtzGkpNuNYHKOT
6MNe1htYl3yJw4BAR8u/USi/tmXPPzIL+MVRany7aa0cwVqdkcBAN/5a7DZ8irkX
