
alter table dmuc_khoaphong add ma_coso nvarchar(10)
alter table kcb_chidinhcls add ma_coso nvarchar(10)
alter table kcb_dangky_kcb add ma_coso nvarchar(10)
alter table kcb_donthuoc add ma_coso nvarchar(10)
alter table kcb_loghuy add ma_coso nvarchar(10)
alter table kcb_luotkham add ma_coso nvarchar(10)
alter table kcb_phieu_dct add ma_coso nvarchar(10)
alter table kcb_phieuchuyenvien add ma_coso nvarchar(10)
alter table kcb_phieuhen_tiemchung add ma_coso nvarchar(10)
alter table kcb_phieuthu add ma_coso nvarchar(10)
alter table kcb_qms add ma_coso nvarchar(10)
alter table kcb_thanhtoan add ma_coso nvarchar(10)
alter table noitru_tamung add ma_coso nvarchar(10)
alter table t_dmuc_kho add ma_coso nvarchar(10) 

alter table Sys_WebServicePath add Ma_CoSo nvarchar(10)
alter table sys_hoadon_mau add ma_coso nvarchar(10)
alter table sys_nghiom_mau add ma_coso nvarchar(10) 

go 
update kcb_luotkham set ma_coso = 'BV01' 
update dmuc_khoaphong set ma_coso = 'BV01'
update kcb_chidinhcls set ma_coso = 'BV01'
update kcb_dangky_kcb set ma_coso = 'BV01'
update kcb_loghuy set ma_coso = 'BV01'
update kcb_phieu_dct set ma_coso = 'BV01'
update kcb_phieuchuyenvien set ma_coso = 'BV01'
update kcb_phieuhen_tiemchung set ma_coso = 'BV01'
update kcb_phieuthu set ma_coso = 'BV01'
update kcb_qms set ma_coso = 'BV01'

update kcb_thanhtoan set ma_coso = 'BV01'

update noitru_tamung set ma_coso = 'BV01'

update t_dmuc_kho set ma_coso = 'BV01'

update sys_hoadon_mau set ma_coso = 'BV01'
update sys_nghiom_mau set ma_coso = 'BV01'
update Sys_WebServicePath set ma_coso = 'BV01'
