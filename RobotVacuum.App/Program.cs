using RobotVacuum.App;
using RobotVacuum.Infrastructure;

var saveService = new JSONSaveService();
new Application(saveService, saveService).Run();
