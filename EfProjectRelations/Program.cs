using EfProjectRelations.Controllers;
using EfProjectRelations.Data;
using EfProjectRelations.Services;

var context = new AppDbContext();
//var groupService = new GroupService(context);
//var groupController = new GroupController(groupService);
//await groupController.SearchByName();
//await groupController.Create();
//var roomService = new RoomService(context);
//var roomController = new RoomController(roomService);
//await roomController.GetById();
var stuService = new StudentService(context);
var stuController = new StudentController(stuService);
await stuController.RemoveStudentFromGroup();