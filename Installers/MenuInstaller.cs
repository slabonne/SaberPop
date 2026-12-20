using SaberPop.UI;
// Attention : le jeu a des classes globales (ex. SettingsFlowCoordinator) qui passent avant les "using".
// Nos classes ont donc un préfixe SaberPop pour éviter toute confusion.
using Zenject;

namespace SaberPop.Installers
{
    internal class MenuInstaller : Installer
    {
        public override void InstallBindings()
        {
            Container.Bind<SettingsHost>().AsSingle();
            Container.BindInterfacesTo<SettingsTab>().AsSingle();

            Container.Bind<SaberPopSettingsViewController>().FromNewComponentAsViewController().AsSingle();
            Container.Bind<SaberPopFlowCoordinator>().FromNewComponentOnNewGameObject().AsSingle();
            Container.BindInterfacesTo<MainMenuButton>().AsSingle();
        }
    }
}
