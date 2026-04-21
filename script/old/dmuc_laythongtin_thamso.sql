Create Proc dmuc_laythongtin_thamso 
@ma_thamso nvarchar(100) 
as 
select *
From Sys_SystemParameters ss 
where (@ma_thamso = '' or ss.sName = @ma_thamso)