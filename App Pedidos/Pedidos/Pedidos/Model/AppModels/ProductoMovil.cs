namespace Pedidos.Model.AppModels
{
    public class ProductoMovil
    {
        public int IdProducto { get; set; }
        public short IdFamilia1 { get; set; }
        public short? IdFamilia2 { get; set; }
        public short? IdFamilia3 { get; set; }
        public short? IdFamilia4 { get; set; }
        public short? IdFamilia5 { get; set; }
        public int ProveedorId { get; set; }
        public short? MarcaId { get; set; }
        public short? CasaComercialId { get; set; }
        public string DescripcionLarga { get; set; }
        public string DescripcionCorta { get; set; }
        public double Existencias { get; set; }
        public double PrecioCosto { get; set; }
        public double PrecioCostoPromedio { get; set; }
        public double PrecioPublico1 { get; set; }
        public double PrecioPublico2 { get; set; }
        public double PrecioPublico3 { get; set; }
        public double PrecioPublico4 { get; set; }
        public double Utilidad1 { get; set; }
        public double Utilidad2 { get; set; }
        public double Utilidad3 { get; set; }
        public double Utilidad4 { get; set; }
        public double Cantidad1 { get; set; }
        public double Cantidad2 { get; set; }
        public double Cantidad3 { get; set; }
        public double Cantidad4 { get; set; }
        public double Dc1 { get; set; }
        public double Dc2 { get; set; }
        public double Dc3 { get; set; }
        public double Dc4 { get; set; }
        public double Dc5 { get; set; }
        public double Df1 { get; set; }
        public double Df2 { get; set; }
        public double Df3 { get; set; }
        public double Df4 { get; set; }
        public double Df5 { get; set; }
        public short IvaCompraId { get; set; }
        public short IvaVentaId { get; set; }
        public bool EsCombo { get; set; }
        public double Embalaje { get; set; }
        public double ImpoConsumo { get; set; }
        public bool VenderXPeso { get; set; }
        public bool VenderXFraccion { get; set; }
        public bool NoManejaInventario { get; set; }
        public bool TieneLote { get; set; }
        public bool TieneSerial { get; set; }
        public bool EsServicio { get; set; }
        public bool EsProduccion { get; set; }
        public bool EsConcesion { get; set; }
        public bool EsObsequio { get; set; }
        public bool PerteneceAsociacion { get; set; }
        public bool ProductoWeb { get; set; }
        public bool EsBolsa { get; set; }
        public bool EsAlterno { get; set; }
        public bool EsAncheta { get; set; }
        public bool Interno { get; set; }
        public ProductoEspecial InformacionVenta { get; set; }
        public string NombreProveedor { get; set; }

        //Propiedades para mostrar en la vista
        public string MostrarExistencias => $"Exist.: {Existencias:##0}";
        public string MostrarPrecio => $"${PrecioPublico1:#,###,##0}";
        public string ShowProductName => DescripcionLarga.ToUpper();
    }
}
