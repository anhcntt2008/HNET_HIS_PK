select * from Sys_Functions where sAssemblyName like N'%vietba%' 

update Sys_Functions set sDLLname = 'VMS.MULTIREPORT', sAssemblyName = REPLACE(sAssemblyName, 'VIETBAIT', 'VMS') where sAssemblyName like N'%vietba%' 