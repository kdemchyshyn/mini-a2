using RobotVacuum.Infrastructure;
using RobotVacuum.Presenter;
using RobotVacuum.View;

var saveService = new JSONSaveService();
new RobotVacuumPresenter(new GUIView(), saveService, saveService).Run();
