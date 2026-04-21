select * From kcb_ketqua_ekip 
go 
create Proc  [dbo].[T_log_insert] 
@Log_Source nvarchar(50), 
@Log_Function_Name nvarchar(30), 
@Log_Action_ID nvarchar(30),  
@Log_User nvarchar(30), 
@Log_Info nvarchar(max),  
@Log_MAC_Address nvarchar(30),
@Log_IP nvarchar(20), 
@Log_Time datetime  
as 
INSERT INTO [dbo].[T_Log]
           ([Log_Source]
           ,[Log_Function_Name]
           ,[Log_Action_ID]
           ,[Log_User]
           ,[Log_Info]
           ,[Log_IP]
           ,[Log_MAC_Address]
           ,[Log_Time])
     VALUES
           (@Log_Source,  
		   @Log_Function_Name, 
		   @Log_Action_ID, 
		   @Log_User, 
		   @Log_Info, 
		   @Log_IP, 
		   @Log_MAC_Address,
		   @Log_Time
		   )
