using RobotVacuum.App;

var saveService = new JSONSaveService();
new Application(saveService, saveService).Run();
