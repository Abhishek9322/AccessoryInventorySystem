using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class newrelationnow : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Assignment_Employee_EmployeeId",
                table: "Assignment");

            migrationBuilder.DropForeignKey(
                name: "FK_Assignment_accessories_AccessoryId",
                table: "Assignment");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceLog_accessories_AccessoryId",
                table: "MaintenanceLog");

            migrationBuilder.DropForeignKey(
                name: "FK_Request_Employee_EmployeeId",
                table: "Request");

            migrationBuilder.DropForeignKey(
                name: "FK_Request_accessories_AccessoryId",
                table: "Request");

            migrationBuilder.DropPrimaryKey(
                name: "PK_accessories",
                table: "accessories");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Request",
                table: "Request");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Employee",
                table: "Employee");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Assignment",
                table: "Assignment");

            migrationBuilder.RenameTable(
                name: "accessories",
                newName: "Accessories");

            migrationBuilder.RenameTable(
                name: "Request",
                newName: "Requests");

            migrationBuilder.RenameTable(
                name: "Employee",
                newName: "Employees");

            migrationBuilder.RenameTable(
                name: "Assignment",
                newName: "Assignments");

            migrationBuilder.RenameIndex(
                name: "IX_Request_EmployeeId",
                table: "Requests",
                newName: "IX_Requests_EmployeeId");

            migrationBuilder.RenameIndex(
                name: "IX_Request_AccessoryId",
                table: "Requests",
                newName: "IX_Requests_AccessoryId");

            migrationBuilder.RenameIndex(
                name: "IX_Assignment_EmployeeId",
                table: "Assignments",
                newName: "IX_Assignments_EmployeeId");

            migrationBuilder.RenameIndex(
                name: "IX_Assignment_AccessoryId",
                table: "Assignments",
                newName: "IX_Assignments_AccessoryId");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Employees",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(
                name: "AccessoryId1",
                table: "Assignments",
                type: "int",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Accessories",
                table: "Accessories",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Requests",
                table: "Requests",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Employees",
                table: "Employees",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Assignments",
                table: "Assignments",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_Email",
                table: "Employees",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Assignments_AccessoryId1",
                table: "Assignments",
                column: "AccessoryId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Assignments_Accessories_AccessoryId",
                table: "Assignments",
                column: "AccessoryId",
                principalTable: "Accessories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Assignments_Accessories_AccessoryId1",
                table: "Assignments",
                column: "AccessoryId1",
                principalTable: "Accessories",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Assignments_Employees_EmployeeId",
                table: "Assignments",
                column: "EmployeeId",
                principalTable: "Employees",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceLog_Accessories_AccessoryId",
                table: "MaintenanceLog",
                column: "AccessoryId",
                principalTable: "Accessories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Requests_Accessories_AccessoryId",
                table: "Requests",
                column: "AccessoryId",
                principalTable: "Accessories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Requests_Employees_EmployeeId",
                table: "Requests",
                column: "EmployeeId",
                principalTable: "Employees",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Assignments_Accessories_AccessoryId",
                table: "Assignments");

            migrationBuilder.DropForeignKey(
                name: "FK_Assignments_Accessories_AccessoryId1",
                table: "Assignments");

            migrationBuilder.DropForeignKey(
                name: "FK_Assignments_Employees_EmployeeId",
                table: "Assignments");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceLog_Accessories_AccessoryId",
                table: "MaintenanceLog");

            migrationBuilder.DropForeignKey(
                name: "FK_Requests_Accessories_AccessoryId",
                table: "Requests");

            migrationBuilder.DropForeignKey(
                name: "FK_Requests_Employees_EmployeeId",
                table: "Requests");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Accessories",
                table: "Accessories");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Requests",
                table: "Requests");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Employees",
                table: "Employees");

            migrationBuilder.DropIndex(
                name: "IX_Employees_Email",
                table: "Employees");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Assignments",
                table: "Assignments");

            migrationBuilder.DropIndex(
                name: "IX_Assignments_AccessoryId1",
                table: "Assignments");

            migrationBuilder.DropColumn(
                name: "AccessoryId1",
                table: "Assignments");

            migrationBuilder.RenameTable(
                name: "Accessories",
                newName: "accessories");

            migrationBuilder.RenameTable(
                name: "Requests",
                newName: "Request");

            migrationBuilder.RenameTable(
                name: "Employees",
                newName: "Employee");

            migrationBuilder.RenameTable(
                name: "Assignments",
                newName: "Assignment");

            migrationBuilder.RenameIndex(
                name: "IX_Requests_EmployeeId",
                table: "Request",
                newName: "IX_Request_EmployeeId");

            migrationBuilder.RenameIndex(
                name: "IX_Requests_AccessoryId",
                table: "Request",
                newName: "IX_Request_AccessoryId");

            migrationBuilder.RenameIndex(
                name: "IX_Assignments_EmployeeId",
                table: "Assignment",
                newName: "IX_Assignment_EmployeeId");

            migrationBuilder.RenameIndex(
                name: "IX_Assignments_AccessoryId",
                table: "Assignment",
                newName: "IX_Assignment_AccessoryId");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Employee",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_accessories",
                table: "accessories",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Request",
                table: "Request",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Employee",
                table: "Employee",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Assignment",
                table: "Assignment",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Assignment_Employee_EmployeeId",
                table: "Assignment",
                column: "EmployeeId",
                principalTable: "Employee",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Assignment_accessories_AccessoryId",
                table: "Assignment",
                column: "AccessoryId",
                principalTable: "accessories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceLog_accessories_AccessoryId",
                table: "MaintenanceLog",
                column: "AccessoryId",
                principalTable: "accessories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Request_Employee_EmployeeId",
                table: "Request",
                column: "EmployeeId",
                principalTable: "Employee",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Request_accessories_AccessoryId",
                table: "Request",
                column: "AccessoryId",
                principalTable: "accessories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
