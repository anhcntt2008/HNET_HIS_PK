--select * from kcb_thanhtoan_phanbotheoPTTT 

alter table kcb_thanhtoan_phanbotheoPTTT add loai_phanbo tinyint  

go 
update kcb_thanhtoan_phanbotheoPTTT set loai_phanbo =0 