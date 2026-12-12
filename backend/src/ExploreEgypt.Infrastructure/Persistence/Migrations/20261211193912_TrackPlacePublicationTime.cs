using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ExploreEgypt.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class TrackPlacePublicationTime : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "PublishedAt",
                table: "Places",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PublishedAt",
                table: "Places");
        }
    }
}
