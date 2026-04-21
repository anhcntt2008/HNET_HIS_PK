--select * from noitru_tamung 

--select * from kcb_thanhtoan_phanbotheoPTTT 

--select * from kcb_thanhtoan_thukhac 

--select * from kcb_loghuy 

--select * from kcb_loghuy_chitiet 


alter table noitru_tamung add lydo_huy nvarchar(255) 
alter table noitru_tamung add da_chot tinyint default(0) 
alter table noitru_tamung add ngay_chot datetime 
alter table noitru_tamung add nguoi_chot nvarchar(30) 

alter table noitru_tamung add ma_pttt nvarchar(30) 
alter table noitru_tamung add id_qly  int   
alter table noitru_tamung add id_thanhtoan bigint    
alter table noitru_tamung add lan_in smallint   