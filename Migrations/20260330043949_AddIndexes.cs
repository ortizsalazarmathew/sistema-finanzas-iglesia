using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ControlIngresosEgresos.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Comprobantes_Movimientos_MovimientoIdMovimiento",
                table: "Comprobantes");

            migrationBuilder.DropForeignKey(
                name: "FK_Movimientos_Categorias_CategoriaIdCategoria",
                table: "Movimientos");

            migrationBuilder.DropForeignKey(
                name: "FK_Movimientos_TiposMovimiento_TipoMovimientoIdTipoMovimiento",
                table: "Movimientos");

            migrationBuilder.DropForeignKey(
                name: "FK_Movimientos_Usuarios_IdUsuario",
                table: "Movimientos");

            migrationBuilder.DropForeignKey(
                name: "FK_Movimientos_Usuarios_IdUsuarioRegistrador",
                table: "Movimientos");

            migrationBuilder.DropForeignKey(
                name: "FK_Usuarios_Personas_PersonaIdPersona",
                table: "Usuarios");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Usuarios",
                table: "Usuarios");

            migrationBuilder.DropIndex(
                name: "IX_Usuarios_PersonaIdPersona",
                table: "Usuarios");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TiposMovimiento",
                table: "TiposMovimiento");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Personas",
                table: "Personas");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Movimientos",
                table: "Movimientos");

            migrationBuilder.DropIndex(
                name: "IX_Movimientos_CategoriaIdCategoria",
                table: "Movimientos");

            migrationBuilder.DropIndex(
                name: "IX_Movimientos_TipoMovimientoIdTipoMovimiento",
                table: "Movimientos");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Comprobantes",
                table: "Comprobantes");

            migrationBuilder.DropIndex(
                name: "IX_Comprobantes_MovimientoIdMovimiento",
                table: "Comprobantes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Categorias",
                table: "Categorias");

            migrationBuilder.DropColumn(
                name: "PersonaIdPersona",
                table: "Usuarios");

            migrationBuilder.DropColumn(
                name: "CategoriaIdCategoria",
                table: "Movimientos");

            migrationBuilder.DropColumn(
                name: "TipoMovimientoIdTipoMovimiento",
                table: "Movimientos");

            migrationBuilder.DropColumn(
                name: "MovimientoIdMovimiento",
                table: "Comprobantes");

            migrationBuilder.RenameTable(
                name: "Usuarios",
                newName: "Usuario");

            migrationBuilder.RenameTable(
                name: "TiposMovimiento",
                newName: "TipoMovimiento");

            migrationBuilder.RenameTable(
                name: "Personas",
                newName: "Persona");

            migrationBuilder.RenameTable(
                name: "Movimientos",
                newName: "Movimiento");

            migrationBuilder.RenameTable(
                name: "Comprobantes",
                newName: "Comprobante");

            migrationBuilder.RenameTable(
                name: "Categorias",
                newName: "Categoria");

            migrationBuilder.RenameIndex(
                name: "IX_Usuarios_Email",
                table: "Usuario",
                newName: "IX_Usuario_Email");

            migrationBuilder.RenameIndex(
                name: "IX_Movimientos_IdUsuarioRegistrador",
                table: "Movimiento",
                newName: "IX_Movimiento_IdUsuarioRegistrador");

            migrationBuilder.RenameIndex(
                name: "IX_Movimientos_IdUsuario",
                table: "Movimiento",
                newName: "IX_Movimiento_IdUsuario");

            migrationBuilder.AlterColumn<bool>(
                name: "Estado",
                table: "TipoMovimiento",
                type: "bit",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "CreatedBy",
                table: "TipoMovimiento",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Estado",
                table: "Movimiento",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Estado",
                table: "Categoria",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Usuario",
                table: "Usuario",
                column: "IdUsuario");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TipoMovimiento",
                table: "TipoMovimiento",
                column: "IdTipoMovimiento");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Persona",
                table: "Persona",
                column: "IdPersona");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Movimiento",
                table: "Movimiento",
                column: "IdMovimiento");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Comprobante",
                table: "Comprobante",
                column: "IdComprobante");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Categoria",
                table: "Categoria",
                column: "IdCategoria");

            migrationBuilder.CreateIndex(
                name: "IX_Usuario_IdPersona",
                table: "Usuario",
                column: "IdPersona");

            migrationBuilder.CreateIndex(
                name: "IX_Movimiento_CreatedAt",
                table: "Movimiento",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Movimiento_Estado",
                table: "Movimiento",
                column: "Estado");

            migrationBuilder.CreateIndex(
                name: "IX_Movimiento_FechaMovimiento",
                table: "Movimiento",
                column: "FechaMovimiento");

            migrationBuilder.CreateIndex(
                name: "IX_Movimiento_IdCategoria",
                table: "Movimiento",
                column: "IdCategoria");

            migrationBuilder.CreateIndex(
                name: "IX_Movimiento_IdTipoMovimiento",
                table: "Movimiento",
                column: "IdTipoMovimiento");

            migrationBuilder.CreateIndex(
                name: "IX_Comprobante_IdMovimiento",
                table: "Comprobante",
                column: "IdMovimiento");

            migrationBuilder.CreateIndex(
                name: "IX_Categoria_Estado",
                table: "Categoria",
                column: "Estado");

            migrationBuilder.AddForeignKey(
                name: "FK_Comprobante_Movimiento_IdMovimiento",
                table: "Comprobante",
                column: "IdMovimiento",
                principalTable: "Movimiento",
                principalColumn: "IdMovimiento",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Movimiento_Categoria_IdCategoria",
                table: "Movimiento",
                column: "IdCategoria",
                principalTable: "Categoria",
                principalColumn: "IdCategoria",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Movimiento_TipoMovimiento_IdTipoMovimiento",
                table: "Movimiento",
                column: "IdTipoMovimiento",
                principalTable: "TipoMovimiento",
                principalColumn: "IdTipoMovimiento",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Movimiento_Usuario_IdUsuario",
                table: "Movimiento",
                column: "IdUsuario",
                principalTable: "Usuario",
                principalColumn: "IdUsuario",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Movimiento_Usuario_IdUsuarioRegistrador",
                table: "Movimiento",
                column: "IdUsuarioRegistrador",
                principalTable: "Usuario",
                principalColumn: "IdUsuario",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Usuario_Persona_IdPersona",
                table: "Usuario",
                column: "IdPersona",
                principalTable: "Persona",
                principalColumn: "IdPersona",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Comprobante_Movimiento_IdMovimiento",
                table: "Comprobante");

            migrationBuilder.DropForeignKey(
                name: "FK_Movimiento_Categoria_IdCategoria",
                table: "Movimiento");

            migrationBuilder.DropForeignKey(
                name: "FK_Movimiento_TipoMovimiento_IdTipoMovimiento",
                table: "Movimiento");

            migrationBuilder.DropForeignKey(
                name: "FK_Movimiento_Usuario_IdUsuario",
                table: "Movimiento");

            migrationBuilder.DropForeignKey(
                name: "FK_Movimiento_Usuario_IdUsuarioRegistrador",
                table: "Movimiento");

            migrationBuilder.DropForeignKey(
                name: "FK_Usuario_Persona_IdPersona",
                table: "Usuario");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Usuario",
                table: "Usuario");

            migrationBuilder.DropIndex(
                name: "IX_Usuario_IdPersona",
                table: "Usuario");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TipoMovimiento",
                table: "TipoMovimiento");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Persona",
                table: "Persona");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Movimiento",
                table: "Movimiento");

            migrationBuilder.DropIndex(
                name: "IX_Movimiento_CreatedAt",
                table: "Movimiento");

            migrationBuilder.DropIndex(
                name: "IX_Movimiento_Estado",
                table: "Movimiento");

            migrationBuilder.DropIndex(
                name: "IX_Movimiento_FechaMovimiento",
                table: "Movimiento");

            migrationBuilder.DropIndex(
                name: "IX_Movimiento_IdCategoria",
                table: "Movimiento");

            migrationBuilder.DropIndex(
                name: "IX_Movimiento_IdTipoMovimiento",
                table: "Movimiento");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Comprobante",
                table: "Comprobante");

            migrationBuilder.DropIndex(
                name: "IX_Comprobante_IdMovimiento",
                table: "Comprobante");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Categoria",
                table: "Categoria");

            migrationBuilder.DropIndex(
                name: "IX_Categoria_Estado",
                table: "Categoria");

            migrationBuilder.RenameTable(
                name: "Usuario",
                newName: "Usuarios");

            migrationBuilder.RenameTable(
                name: "TipoMovimiento",
                newName: "TiposMovimiento");

            migrationBuilder.RenameTable(
                name: "Persona",
                newName: "Personas");

            migrationBuilder.RenameTable(
                name: "Movimiento",
                newName: "Movimientos");

            migrationBuilder.RenameTable(
                name: "Comprobante",
                newName: "Comprobantes");

            migrationBuilder.RenameTable(
                name: "Categoria",
                newName: "Categorias");

            migrationBuilder.RenameIndex(
                name: "IX_Usuario_Email",
                table: "Usuarios",
                newName: "IX_Usuarios_Email");

            migrationBuilder.RenameIndex(
                name: "IX_Movimiento_IdUsuarioRegistrador",
                table: "Movimientos",
                newName: "IX_Movimientos_IdUsuarioRegistrador");

            migrationBuilder.RenameIndex(
                name: "IX_Movimiento_IdUsuario",
                table: "Movimientos",
                newName: "IX_Movimientos_IdUsuario");

            migrationBuilder.AddColumn<int>(
                name: "PersonaIdPersona",
                table: "Usuarios",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "Estado",
                table: "TiposMovimiento",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<int>(
                name: "CreatedBy",
                table: "TiposMovimiento",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Estado",
                table: "Movimientos",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddColumn<int>(
                name: "CategoriaIdCategoria",
                table: "Movimientos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TipoMovimientoIdTipoMovimiento",
                table: "Movimientos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MovimientoIdMovimiento",
                table: "Comprobantes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "Estado",
                table: "Categorias",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Usuarios",
                table: "Usuarios",
                column: "IdUsuario");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TiposMovimiento",
                table: "TiposMovimiento",
                column: "IdTipoMovimiento");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Personas",
                table: "Personas",
                column: "IdPersona");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Movimientos",
                table: "Movimientos",
                column: "IdMovimiento");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Comprobantes",
                table: "Comprobantes",
                column: "IdComprobante");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Categorias",
                table: "Categorias",
                column: "IdCategoria");

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_PersonaIdPersona",
                table: "Usuarios",
                column: "PersonaIdPersona");

            migrationBuilder.CreateIndex(
                name: "IX_Movimientos_CategoriaIdCategoria",
                table: "Movimientos",
                column: "CategoriaIdCategoria");

            migrationBuilder.CreateIndex(
                name: "IX_Movimientos_TipoMovimientoIdTipoMovimiento",
                table: "Movimientos",
                column: "TipoMovimientoIdTipoMovimiento");

            migrationBuilder.CreateIndex(
                name: "IX_Comprobantes_MovimientoIdMovimiento",
                table: "Comprobantes",
                column: "MovimientoIdMovimiento");

            migrationBuilder.AddForeignKey(
                name: "FK_Comprobantes_Movimientos_MovimientoIdMovimiento",
                table: "Comprobantes",
                column: "MovimientoIdMovimiento",
                principalTable: "Movimientos",
                principalColumn: "IdMovimiento",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Movimientos_Categorias_CategoriaIdCategoria",
                table: "Movimientos",
                column: "CategoriaIdCategoria",
                principalTable: "Categorias",
                principalColumn: "IdCategoria",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Movimientos_TiposMovimiento_TipoMovimientoIdTipoMovimiento",
                table: "Movimientos",
                column: "TipoMovimientoIdTipoMovimiento",
                principalTable: "TiposMovimiento",
                principalColumn: "IdTipoMovimiento",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Movimientos_Usuarios_IdUsuario",
                table: "Movimientos",
                column: "IdUsuario",
                principalTable: "Usuarios",
                principalColumn: "IdUsuario",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Movimientos_Usuarios_IdUsuarioRegistrador",
                table: "Movimientos",
                column: "IdUsuarioRegistrador",
                principalTable: "Usuarios",
                principalColumn: "IdUsuario",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Usuarios_Personas_PersonaIdPersona",
                table: "Usuarios",
                column: "PersonaIdPersona",
                principalTable: "Personas",
                principalColumn: "IdPersona",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
