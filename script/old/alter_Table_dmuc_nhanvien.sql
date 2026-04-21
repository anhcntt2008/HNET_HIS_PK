select * from dmuc_nhanvien 



alter table dmuc_nhanvien add gioihan_kham decimal(18,2)


alter table dmuc_nhanvien add ngaycap_cchn datetime 

alter table dmuc_nhanvien add dien_thoai nvarchar(20) 
alter table dmuc_nhanvien add sign_user nvarchar(20)  
alter table dmuc_nhanvien add sign_pass nvarchar(20) 
alter table dmuc_nhanvien add sign_image image
alter table dmuc_nhanvien add card_image image
alter table dmuc_nhanvien add ma_loai_kcb nvarchar(2) 
alter table dmuc_nhanvien add ma_khoa nvarchar(20)  
alter table dmuc_nhanvien add ten_khoa nvarchar(100) 
alter table dmuc_nhanvien add ma_bhxh nvarchar(100)  
alter table dmuc_nhanvien add gioi_tinh nvarchar(2)   
alter table dmuc_nhanvien add ngay_sinh datetime 
alter table dmuc_nhanvien add chucdanh_nn nvarchar(20) 
alter table dmuc_nhanvien add vi_tri nvarchar(2) 
alter table dmuc_nhanvien add noicap_cchn nvarchar(255)  

alter table dmuc_nhanvien add phamvi_cm nvarchar(8) 
alter table dmuc_nhanvien add phamvi_cmbs nvarchar(50) 
alter table dmuc_nhanvien add dvkt_khac nvarchar(500)  
alter table dmuc_nhanvien add vb_phancong nvarchar(50) 
alter table dmuc_nhanvien add thoigian_dk nvarchar(5) 
alter table dmuc_nhanvien add thoigian_ngay nvarchar(200) 
alter table dmuc_nhanvien add thoigian_tuan nvarchar(10)  
alter table dmuc_nhanvien add cskcb_khac nvarchar(10)  
alter table dmuc_nhanvien add cskcb_cgkt nvarchar(10) 
alter table dmuc_nhanvien add qd_cgkt nvarchar(10)  
alter table dmuc_nhanvien add user_cts nvarchar(max) 


