CREATE PROCEDURE [dbo].[inphieu_kcb_thamkham_dinhduong]
	@id_phieukham bigint = 32777
AS
	SELECT kpd.*,
	       (kl.mathe_bhyt + '-' + kl.noi_dongtruso_kcbbd + kl.ma_kcbbd) AS mathe_bhyt,
	       kl.noicap_bhyt,
	       upper(kdb.ten_benhnhan) AS ten_benhnhan,
	       kdb.dia_chi,
	       kdb.gioi_tinh,
	       kdb.ngay_sinh,
	       kdb.nam_sinh,
	       kdb.dien_thoai,
	       kdb.email,
	       kl.ngay_tiepdon,
	       kl.ngaybatdau_bhyt,
	       kl.ngayketthuc_bhyt
	FROM   kcb_phieukham_dinhduong kpd
			inner join kcb_danhsach_benhnhan kdb on kpd.id_benhnhan = kdb.id_benhnhan
			inner join kcb_luotkham kl on kpd.ma_luotkham = kl.ma_luotkham and kpd.id_benhnhan = kl.id_benhnhan
			inner join kcb_dangky_kcb kdk on kpd.id_dangky_kham = kdk.id_kham
	where kpd.id_phieukham = @id_phieukham

GO


