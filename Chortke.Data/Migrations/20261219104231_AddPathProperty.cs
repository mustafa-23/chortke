using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Chortke.Data.Migrations
{
	/// <inheritdoc />
	public partial class AddPathProperty : Migration
	{
		/// <inheritdoc />
		protected override void Up(MigrationBuilder migrationBuilder)
		{
			migrationBuilder.AddColumn<string>(
				name: "Path",
				table: "Books",
				type: "TEXT",
				maxLength: 256,
				nullable: false,
				defaultValue: "");
			migrationBuilder.Sql("""
				
				WITH RECURSIVE BookPaths(Id, Path) AS
				(
					SELECT Id, Name
					FROM Books
					WHERE ParentId IS NULL

					UNION ALL

					SELECT b.Id, bp.Path || ' / ' || b.Name
					FROM Books b
					INNER JOIN BookPaths bp ON b.ParentId = bp.Id
				)
				UPDATE Books
				SET Path = (
					SELECT Path
					FROM BookPaths
					WHERE BookPaths.Id = Books.Id
				);
				
				""");
		}

		/// <inheritdoc />
		protected override void Down(MigrationBuilder migrationBuilder)
		{
			migrationBuilder.DropColumn(
				name: "Path",
				table: "Books");
		}
	}
}
