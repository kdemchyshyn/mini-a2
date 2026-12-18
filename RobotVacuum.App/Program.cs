using RobotVacuum.Infrastructure;
using RobotVacuum.Presenter;
using RobotVacuum.View;

var saveService = new JSONSaveService();
new RobotVacuumPresenter(new ConsoleView(), saveService, saveService).Run();
