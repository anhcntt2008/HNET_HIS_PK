


create Proc [dbo].[goi_kiemtra_sudung] 
@id_goi int = 1
as 
select distinct(P.ID_GOI_DVU) as ID_GOI_DVU
From (

select distinct(id_goi) as ID_GOI_DVU from kcb_dangky_kcb where id_goi = @id_goi
union all 

select distinct(id_goi) as ID_GOI_DVU from kcb_chidinhcls_chitiet where id_goi  = @id_goi 
union all 

select distinct(id_goi) as ID_GOI_DVU from kcb_thanhtoan_chitiet where id_goi  = @id_goi
union all 
select distinct(id_goikham) as ID_GOI_DVU from goikham_quanly where id_goikham  = @id_goi
) as P