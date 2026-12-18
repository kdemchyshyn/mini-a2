using RobotVacuum.Infrastructure;
using RobotVacuum.Presenter;
using RobotVacuum.View;

var saveService = new JSONSaveService();
IRobotVacuumView view = args.Contains("--gui") ? new GUIView() : new ConsoleView();
new RobotVacuumPresenter(view, saveService, saveService).Run();
