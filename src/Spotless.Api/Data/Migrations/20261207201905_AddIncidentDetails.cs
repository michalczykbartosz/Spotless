using System;
using Microsoft.EntityFrameworkCore.Migrations;
using NetTopologySuite.Geometries;

#nullable disable

namespace Spotless.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddIncidentDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "IncidentId",
                table: "Photos",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EscalationReason",
                table: "Incidents",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<Point>(
                name: "Location",
                table: "Incidents",
                type: "geography (point, 4326)",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "LocationAccuracyM",
                table: "Incidents",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ResolvedBy",
                table: "Incidents",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Photos_IncidentId",
                table: "Photos",
                column: "IncidentId");

            migrationBuilder.CreateIndex(
                name: "IX_Incidents_Status_CreatedAt",
                table: "Incidents",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.AddForeignKey(
                name: "FK_Photos_Incidents_IncidentId",
                table: "Photos",
                column: "IncidentId",
                principalTable: "Incidents",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Photos_Incidents_IncidentId",
                table: "Photos");

            migrationBuilder.DropIndex(
                name: "IX_Photos_IncidentId",
                table: "Photos");

            migrationBuilder.DropIndex(
                name: "IX_Incidents_Status_CreatedAt",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "IncidentId",
                table: "Photos");

            migrationBuilder.DropColumn(
                name: "EscalationReason",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "Location",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "LocationAccuracyM",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "ResolvedBy",
                table: "Incidents");
        }
    }
}
