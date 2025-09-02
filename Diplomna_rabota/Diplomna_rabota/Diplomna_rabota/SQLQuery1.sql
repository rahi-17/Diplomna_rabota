create table admin
(
id int primary key identity (1,1),
email varchar(max)null,
username varchar(max)null,
pssword varchar(max)null,
date_created date null,
role1 varchar(max)null
)