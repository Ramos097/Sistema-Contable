using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sistema_Contable.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "empresas",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    nombre = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    nombre_comercial = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    tipo_identificacion = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false),
                    numero_identificacion = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    email = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    telefono_codigo_pais = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: false),
                    telefono_numero = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    correo_electronico = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    provincia = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    canton = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    distrito = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    barrio = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    otras_senas = table.Column<string>(type: "text", nullable: true),
                    codigo_actividad = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    plan = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    moneda_default = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false),
                    creado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    actualizado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_empresas", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "categorias",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    empresa_id = table.Column<Guid>(type: "uuid", nullable: true),
                    nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    tipo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    descripcion = table.Column<string>(type: "text", nullable: true),
                    color = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: false),
                    padre_id = table.Column<Guid>(type: "uuid", nullable: true),
                    codigo_contable = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    activo = table.Column<bool>(type: "boolean", nullable: false),
                    orden = table.Column<int>(type: "integer", nullable: false),
                    creado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    actualizado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_categorias", x => x.id);
                    table.ForeignKey(
                        name: "FK_categorias_categorias_padre_id",
                        column: x => x.padre_id,
                        principalTable: "categorias",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_categorias_empresas_empresa_id",
                        column: x => x.empresa_id,
                        principalTable: "empresas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "configuracion_correo",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    empresa_id = table.Column<Guid>(type: "uuid", nullable: false),
                    servidor_imap = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    puerto = table.Column<int>(type: "integer", nullable: false),
                    usar_ssl = table.Column<bool>(type: "boolean", nullable: false),
                    email_cuenta = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    password_cifrado = table.Column<string>(type: "text", nullable: false),
                    carpeta = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    filtro_asunto = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    solo_no_leidos = table.Column<bool>(type: "boolean", nullable: false),
                    intervalo_minutos = table.Column<int>(type: "integer", nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false),
                    ultima_sincronizacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    creado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    actualizado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_configuracion_correo", x => x.id);
                    table.ForeignKey(
                        name: "FK_configuracion_correo_empresas_empresa_id",
                        column: x => x.empresa_id,
                        principalTable: "empresas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "usuarios",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    empresa_id = table.Column<Guid>(type: "uuid", nullable: false),
                    nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    email = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    password_hash = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    rol = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false),
                    ultimo_acceso = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    creado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    actualizado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_usuarios", x => x.id);
                    table.ForeignKey(
                        name: "FK_usuarios_empresas_empresa_id",
                        column: x => x.empresa_id,
                        principalTable: "empresas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "facturas",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    empresa_id = table.Column<Guid>(type: "uuid", nullable: false),
                    categoria_id = table.Column<Guid>(type: "uuid", nullable: true),
                    clave_numerica = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    numero_consecutivo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    tipo_comprobante = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    fecha_emision = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    fecha_recepcion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    emisor_nombre = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    emisor_nombre_comercial = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    emisor_tipo_id = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    emisor_numero_id = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    emisor_email = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    emisor_telefono = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    emisor_provincia = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    emisor_canton = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    emisor_distrito = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    emisor_direccion = table.Column<string>(type: "text", nullable: true),
                    emisor_codigo_actividad = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    receptor_nombre = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    receptor_tipo_id = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    receptor_numero_id = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    receptor_email = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    receptor_telefono = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    receptor_provincia = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    receptor_canton = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    receptor_distrito = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    receptor_direccion = table.Column<string>(type: "text", nullable: true),
                    condicion_venta = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    plazo_credito = table.Column<int>(type: "integer", nullable: false),
                    medio_pago = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    codigo_moneda = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    tipo_cambio = table.Column<decimal>(type: "numeric", nullable: false),
                    total_mercancias_gravadas = table.Column<decimal>(type: "numeric", nullable: false),
                    total_mercancias_exentas = table.Column<decimal>(type: "numeric", nullable: false),
                    total_merc_exonerada = table.Column<decimal>(type: "numeric", nullable: false),
                    total_servicios_gravados = table.Column<decimal>(type: "numeric", nullable: false),
                    total_servicios_exentos = table.Column<decimal>(type: "numeric", nullable: false),
                    total_servicios_exonerado = table.Column<decimal>(type: "numeric", nullable: false),
                    total_gravado = table.Column<decimal>(type: "numeric", nullable: false),
                    total_exento = table.Column<decimal>(type: "numeric", nullable: false),
                    total_exonerado = table.Column<decimal>(type: "numeric", nullable: false),
                    total_no_sujeto = table.Column<decimal>(type: "numeric", nullable: false),
                    total_venta = table.Column<decimal>(type: "numeric", nullable: false),
                    total_descuentos = table.Column<decimal>(type: "numeric", nullable: false),
                    total_venta_neta = table.Column<decimal>(type: "numeric", nullable: false),
                    total_impuesto = table.Column<decimal>(type: "numeric", nullable: false),
                    total_otros_cargos = table.Column<decimal>(type: "numeric", nullable: false),
                    total_comprobante = table.Column<decimal>(type: "numeric", nullable: false),
                    origen = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    email_origen = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    archivo_xml_ruta = table.Column<string>(type: "text", nullable: true),
                    archivo_pdf_ruta = table.Column<string>(type: "text", nullable: true),
                    xml_completo = table.Column<string>(type: "text", nullable: true),
                    estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mes_cierre = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: true),
                    observaciones = table.Column<string>(type: "text", nullable: true),
                    otros_contenido = table.Column<string>(type: "text", nullable: true),
                    proveedor_sistemas = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    creada_por = table.Column<Guid>(type: "uuid", nullable: true),
                    creado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    actualizado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_facturas", x => x.id);
                    table.ForeignKey(
                        name: "FK_facturas_categorias_categoria_id",
                        column: x => x.categoria_id,
                        principalTable: "categorias",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_facturas_empresas_empresa_id",
                        column: x => x.empresa_id,
                        principalTable: "empresas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "detalle_factura",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    factura_id = table.Column<Guid>(type: "uuid", nullable: false),
                    numero_linea = table.Column<int>(type: "integer", nullable: false),
                    codigo_cabys = table.Column<string>(type: "character varying(13)", maxLength: 13, nullable: true),
                    descripcion = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    cantidad = table.Column<decimal>(type: "numeric", nullable: false),
                    unidad_medida = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    precio_unitario = table.Column<decimal>(type: "numeric", nullable: false),
                    monto_total = table.Column<decimal>(type: "numeric", nullable: false),
                    subtotal = table.Column<decimal>(type: "numeric", nullable: false),
                    base_imponible = table.Column<decimal>(type: "numeric", nullable: false),
                    monto_descuento = table.Column<decimal>(type: "numeric", nullable: false),
                    naturaleza_descuento = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    impuesto_codigo = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    impuesto_tarifa = table.Column<decimal>(type: "numeric", nullable: false),
                    impuesto_monto = table.Column<decimal>(type: "numeric", nullable: false),
                    impuesto_codigo_tarifa = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    impuesto_exento = table.Column<bool>(type: "boolean", nullable: false),
                    impuesto_asumido_emisor = table.Column<decimal>(type: "numeric", nullable: false),
                    impuesto_neto = table.Column<decimal>(type: "numeric", nullable: false),
                    monto_total_linea = table.Column<decimal>(type: "numeric", nullable: false),
                    orden = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_detalle_factura", x => x.id);
                    table.ForeignKey(
                        name: "FK_detalle_factura_facturas_factura_id",
                        column: x => x.factura_id,
                        principalTable: "facturas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "factura_medios_pago",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    factura_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tipo_medio_pago = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false),
                    total_medio_pago = table.Column<decimal>(type: "numeric", nullable: false),
                    orden = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_factura_medios_pago", x => x.id);
                    table.ForeignKey(
                        name: "FK_factura_medios_pago_facturas_factura_id",
                        column: x => x.factura_id,
                        principalTable: "facturas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_categorias_empresa_id",
                table: "categorias",
                column: "empresa_id");

            migrationBuilder.CreateIndex(
                name: "IX_categorias_padre_id",
                table: "categorias",
                column: "padre_id");

            migrationBuilder.CreateIndex(
                name: "IX_configuracion_correo_empresa_id",
                table: "configuracion_correo",
                column: "empresa_id");

            migrationBuilder.CreateIndex(
                name: "IX_detalle_factura_factura_id",
                table: "detalle_factura",
                column: "factura_id");

            migrationBuilder.CreateIndex(
                name: "IX_factura_medios_pago_factura_id",
                table: "factura_medios_pago",
                column: "factura_id");

            migrationBuilder.CreateIndex(
                name: "IX_facturas_categoria_id",
                table: "facturas",
                column: "categoria_id");

            migrationBuilder.CreateIndex(
                name: "IX_facturas_empresa_id",
                table: "facturas",
                column: "empresa_id");

            migrationBuilder.CreateIndex(
                name: "IX_usuarios_empresa_id",
                table: "usuarios",
                column: "empresa_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "configuracion_correo");

            migrationBuilder.DropTable(
                name: "detalle_factura");

            migrationBuilder.DropTable(
                name: "factura_medios_pago");

            migrationBuilder.DropTable(
                name: "usuarios");

            migrationBuilder.DropTable(
                name: "facturas");

            migrationBuilder.DropTable(
                name: "categorias");

            migrationBuilder.DropTable(
                name: "empresas");
        }
    }
}
