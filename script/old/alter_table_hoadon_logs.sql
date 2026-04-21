select * from hoadon_logs 
alter table hoadon_logs add loai_xuat tinyint default(0)  

go  
update hoadon_logs set loai_xuat = 0