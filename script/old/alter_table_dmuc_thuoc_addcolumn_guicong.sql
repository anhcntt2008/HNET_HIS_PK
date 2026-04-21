select * from dmuc_thuoc 


alter table dmuc_thuoc add gui_cong tinyint default(0)  
go
update dmuc_thuoc set gui_cong = 1