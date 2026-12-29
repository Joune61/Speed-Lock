// Penceredeki bütün metinler, sekiz dilde. Sıra: Türkçe, English, Deutsch, Français, Español, Português, Русский, 中文.
using System;
using System.Collections.Generic;

public static class Dil
{
    public static readonly string[] Kodlar = { "tr", "en", "de", "fr", "es", "pt", "ru", "zh" };
    public static readonly string[] Adlar = { "Türkçe", "English", "Deutsch", "Français", "Español", "Português (BR)", "Русский", "简体中文" };

    // Seçili dilin sırası.
    public static int Secili = 1;

    // Windows dilini seçer; desteklenmiyorsa İngilizce.
    public static void WindowsDili(string kod) { Secili = Math.Max(Array.IndexOf(Kodlar, kod), -1); if (Secili < 0) Secili = 1; }

    public static string Al(string ad) { return Metin[ad][Secili]; }

    public static readonly Dictionary<string, string[]> Metin = new Dictionary<string, string[]>
    {
        { "baslik", new[] { "{0} Kurulum", "{0} Setup", "{0} Setup", "Installation de {0}", "Instalador de {0}", "Instalador do {0}", "Установка {0}", "{0} 安装程序" } },
        { "dil", new[] { "Dil", "Language", "Sprache", "Langue", "Idioma", "Idioma", "Язык", "语言" } },
        { "mod_kur", new[] { "KUR", "INSTALL", "INSTALLIEREN", "INSTALLER", "INSTALAR", "INSTALAR", "УСТАНОВИТЬ", "安装" } },
        { "mod_yeniden", new[] { "YENİDEN KUR", "REINSTALL", "NEU INSTALLIEREN", "RÉINSTALLER", "REINSTALAR", "REINSTALAR", "ПЕРЕУСТАНОВИТЬ", "重新安装" } },
        { "mod_guncelle", new[] { "GÜNCELLE", "UPDATE", "AKTUALISIEREN", "METTRE À JOUR", "ACTUALIZAR", "ATUALIZAR", "ОБНОВИТЬ", "更新" } },
        { "eskiye_b", new[] { "Daha yeni sürüm kurulu", "A newer version is installed", "Eine neuere Version ist installiert", "Une version plus récente est installée", "Hay una versión más nueva instalada", "Há uma versão mais nova instalada", "Установлена более новая версия", "已安装更新的版本" } },
        { "eskiye_m", new[] { "Kurulu sürüm: {0}\nBu kurulumdaki sürüm: {1}\n\nEski sürüme dönülsün mü?", "Installed version: {0}\nVersion in this setup: {1}\n\nGo back to the older version?", "Installierte Version: {0}\nVersion in diesem Setup: {1}\n\nZur älteren Version zurückkehren?", "Version installée : {0}\nVersion de cet installateur : {1}\n\nRevenir à l'ancienne version ?", "Versión instalada: {0}\nVersión de este instalador: {1}\n\n¿Volver a la versión anterior?", "Versão instalada: {0}\nVersão deste instalador: {1}\n\nVoltar para a versão anterior?", "Установленная версия: {0}\nВерсия в этом установщике: {1}\n\nВернуться к старой версии?", "已安装版本：{0}\n此安装程序的版本：{1}\n\n要恢复到旧版本吗？" } },
        { "yedek", new[] { "Önceki dosyan saklandı: {0}", "Your previous file was kept: {0}", "Deine vorherige Datei wurde behalten: {0}", "Votre fichier précédent a été conservé : {0}", "Se conservó tu archivo anterior: {0}", "Seu arquivo anterior foi mantido: {0}", "Прежний файл сохранён: {0}", "已保留你之前的文件：{0}" } },
        { "kaldir", new[] { "Kaldır", "Remove", "Entfernen", "Supprimer", "Quitar", "Remover", "Удалить", "移除" } },
        { "kur", new[] { "Kur", "Install", "Installieren", "Installer", "Instalar", "Instalar", "Установить", "安装" } },
        { "guncelle", new[] { "Güncelle", "Update", "Aktualisieren", "Mettre à jour", "Actualizar", "Atualizar", "Обновить", "更新" } },
        { "yeniden_dene", new[] { "Yeniden dene", "Try again", "Erneut versuchen", "Réessayer", "Reintentar", "Tentar de novo", "Повторить", "重试" } },
        { "sec", new[] { "Seç", "Choose", "Auswählen", "Choisir", "Elegir", "Escolher", "Выбрать", "选择" } },
        { "degistir", new[] { "Değiştir", "Change", "Ändern", "Changer", "Cambiar", "Alterar", "Изменить", "更改" } },
        { "tamam", new[] { "Tamam", "OK", "OK", "OK", "Aceptar", "OK", "ОК", "确定" } },
        { "vazgec", new[] { "Vazgeç", "Cancel", "Abbrechen", "Annuler", "Cancelar", "Cancelar", "Отмена", "取消" } },
        { "simdi_degil", new[] { "Şimdi değil", "Not now", "Nicht jetzt", "Pas maintenant", "Ahora no", "Agora não", "Не сейчас", "暂不" } },
        { "indir_kur", new[] { "İndir ve kur", "Download and install", "Laden und installieren", "Télécharger et installer", "Descargar e instalar", "Baixar e instalar", "Скачать и установить", "下载并安装" } },
        { "yinede", new[] { "Yine de kur", "Install anyway", "Trotzdem installieren", "Installer quand même", "Instalar igualmente", "Instalar mesmo assim", "Всё равно установить", "仍要安装" } },
        { "alta", new[] { "Alta al", "Minimize", "Minimieren", "Réduire", "Minimizar", "Minimizar", "Свернуть", "最小化" } },
        { "kapat", new[] { "Kapat", "Close", "Schließen", "Fermer", "Cerrar", "Fechar", "Закрыть", "关闭" } },
        { "port", new[] { "Port", "Port", "Port", "Port", "Port", "Port", "Порт", "移植版" } },
        { "klasor", new[] { "Klasör", "Folder", "Ordner", "Dossier", "Carpeta", "Pasta", "Папка", "文件夹" } },
        { "diger", new[] { "Diğer", "Other", "Andere", "Autre", "Otro", "Outro", "Другой", "其他" } },
        { "bulundu", new[] { "bulundu", "found", "gefunden", "trouvé", "encontrado", "encontrado", "найден", "已找到" } },
        { "araniyor", new[] { "Bilgisayardaki portlar aranıyor...", "Looking for ports on this PC...", "Ports auf diesem PC werden gesucht...", "Recherche des ports sur ce PC...", "Buscando ports en este PC...", "Procurando ports neste PC...", "Поиск портов на этом компьютере...", "正在查找此电脑上的移植版..." } },
        { "bulunamadi", new[] { "Bulunamadı. Portun .exe dosyasını seç.", "Not found. Choose the port's .exe file.", "Nicht gefunden. Wähle die .exe-Datei des Ports.", "Introuvable. Choisissez le fichier .exe du port.", "No encontrado. Elige el archivo .exe del port.", "Não encontrado. Escolha o arquivo .exe do port.", "Не найден. Выберите .exe-файл порта.", "未找到。请选择移植版的 .exe 文件。" } },
        { "yanlis", new[] { "Bu klasörde desteklenen bir port bulunamadı.", "No supported port was found in this folder.", "In diesem Ordner wurde kein unterstützter Port gefunden.", "Aucun port pris en charge dans ce dossier.", "No hay ningún port compatible en esta carpeta.", "Nenhum port compatível nesta pasta.", "В этой папке нет поддерживаемого порта.", "此文件夹中没有受支持的移植版。" } },
        { "kanca_yok", new[] {
            "Önce portta Mods > Add a script hook ile VISE for Kelvaroq'u ekle, sonra vise_kelvaroq_hook.dll dosyasını seç.",
            "First add VISE for Kelvaroq in the port with Mods > Add a script hook, then choose vise_kelvaroq_hook.dll.",
            "Füge zuerst im Port über Mods > Add a script hook VISE for Kelvaroq hinzu und wähle dann vise_kelvaroq_hook.dll.",
            "Ajoutez d'abord VISE for Kelvaroq dans le port (Mods > Add a script hook), puis choisissez vise_kelvaroq_hook.dll.",
            "Primero añade VISE for Kelvaroq en el port con Mods > Add a script hook y luego elige vise_kelvaroq_hook.dll.",
            "Primeiro adicione o VISE for Kelvaroq no port em Mods > Add a script hook e depois escolha vise_kelvaroq_hook.dll.",
            "Сначала добавьте VISE for Kelvaroq в порте: Mods > Add a script hook, затем выберите vise_kelvaroq_hook.dll.",
            "请先在移植版的 Mods > Add a script hook 中添加 VISE for Kelvaroq，然后选择 vise_kelvaroq_hook.dll。" } },
        { "vise_once", new[] { "Önce portu seç.", "Choose the port first.", "Wähle zuerst den Port.", "Choisissez d'abord le port.", "Elige primero el port.", "Escolha primeiro o port.", "Сначала выберите порт.", "请先选择移植版。" } },
        { "vise_yok", new[] { "Kurulu değil. Mod için gerekli.", "Not installed. The mod needs it.", "Nicht installiert. Die Mod benötigt es.", "Non installé. Le mod en a besoin.", "No instalado. El mod lo necesita.", "Não instalado. O mod precisa dele.", "Не установлен. Нужен для мода.", "未安装。模组需要它。" } },
        { "vise_kurulu", new[] { "Kurulu: {0}", "Installed: {0}", "Installiert: {0}", "Installé : {0}", "Instalado: {0}", "Instalado: {0}", "Установлен: {0}", "已安装：{0}" } },
        { "vise_yeni", new[] { "Yeni sürüm var: {0} → {1}", "New version: {0} → {1}", "Neue Version: {0} → {1}", "Nouvelle version : {0} → {1}", "Nueva versión: {0} → {1}", "Nova versão: {0} → {1}", "Новая версия: {0} → {1}", "有新版本：{0} → {1}" } },
        { "guncel", new[] { "güncel", "up to date", "aktuell", "à jour", "al día", "atualizado", "актуален", "已是最新" } },
        { "denetleniyor", new[] { "sürüm denetleniyor...", "checking version...", "Version wird geprüft...", "vérification...", "comprobando versión...", "verificando versão...", "проверка версии...", "正在检查版本..." } },
        { "denetlenemedi", new[] { "yeni sürüm denetlenemedi", "could not check for updates", "Prüfung nicht möglich", "vérification impossible", "no se pudo comprobar", "não foi possível verificar", "не удалось проверить", "无法检查更新" } },
        { "kurulu", new[] { "Kurulu", "Installed", "Installiert", "Installé", "Instalado", "Instalado", "Установлен", "已安装" } },
        { "kurulu_degil", new[] { "Kurulu değil", "Not installed", "Nicht installiert", "Non installé", "No instalado", "Não instalado", "Не установлен", "未安装" } },
        { "inet", new[] { "VISE sayfasına ulaşılamadı. İnternet bağlantını kontrol et.", "Could not reach the VISE page. Check your internet connection.", "Die VISE-Seite ist nicht erreichbar. Prüfe deine Internetverbindung.", "Page VISE inaccessible. Vérifiez votre connexion Internet.", "No se pudo acceder a la página de VISE. Comprueba tu conexión.", "Não foi possível acessar a página do VISE. Verifique sua conexão.", "Страница VISE недоступна. Проверьте подключение к интернету.", "无法访问 VISE 页面。请检查网络连接。" } },
        { "guncel_b", new[] { "VISE güncellemesi var", "VISE update available", "VISE-Update verfügbar", "Mise à jour de VISE disponible", "Actualización de VISE disponible", "Atualização do VISE disponível", "Доступно обновление VISE", "VISE 有可用更新" } },
        { "guncel_m", new[] {
            "Kurulu sürüm: {0}\nYeni sürüm: {1}\n\nResmî GitHub sayfasından indirilip güncellensin mi? Oyun kapalı olmalı.",
            "Installed version: {0}\nNew version: {1}\n\nDownload it from the official GitHub page and update? The game must be closed.",
            "Installierte Version: {0}\nNeue Version: {1}\n\nVon der offiziellen GitHub-Seite laden und aktualisieren? Das Spiel muss geschlossen sein.",
            "Version installée : {0}\nNouvelle version : {1}\n\nLa télécharger depuis la page GitHub officielle et mettre à jour ? Le jeu doit être fermé.",
            "Versión instalada: {0}\nVersión nueva: {1}\n\n¿Descargarla de la página oficial de GitHub y actualizar? El juego debe estar cerrado.",
            "Versão instalada: {0}\nVersão nova: {1}\n\nBaixar da página oficial do GitHub e atualizar? O jogo precisa estar fechado.",
            "Установленная версия: {0}\nНовая версия: {1}\n\nСкачать с официальной страницы GitHub и обновить? Игра должна быть закрыта.",
            "已安装版本：{0}\n新版本：{1}\n\n要从官方 GitHub 页面下载并更新吗？请先关闭游戏。" } },
        { "yok_b", new[] { "VISE bulunamadı", "VISE not found", "VISE nicht gefunden", "VISE introuvable", "VISE no encontrado", "VISE não encontrado", "VISE не найден", "未找到 VISE" } },
        { "yok_m", new[] {
            "Mod, VISE olmadan çalışmaz.\n\nSon sürüm ({0}) resmî GitHub sayfasından indirilip kurulsun mu? Oyun kapalı olmalı.",
            "The mod does not work without VISE.\n\nDownload the latest version ({0}) from the official GitHub page and install it? The game must be closed.",
            "Die Mod funktioniert nicht ohne VISE.\n\nDie neueste Version ({0}) von der offiziellen GitHub-Seite laden und installieren? Das Spiel muss geschlossen sein.",
            "Le mod ne fonctionne pas sans VISE.\n\nTélécharger la dernière version ({0}) depuis la page GitHub officielle et l'installer ? Le jeu doit être fermé.",
            "El mod no funciona sin VISE.\n\n¿Descargar la última versión ({0}) de la página oficial de GitHub e instalarla? El juego debe estar cerrado.",
            "O mod não funciona sem o VISE.\n\nBaixar a versão mais recente ({0}) da página oficial do GitHub e instalar? O jogo precisa estar fechado.",
            "Мод не работает без VISE.\n\nСкачать последнюю версию ({0}) с официальной страницы GitHub и установить? Игра должна быть закрыта.",
            "没有 VISE，模组无法运行。\n\n要从官方 GitHub 页面下载并安装最新版本（{0}）吗？请先关闭游戏。" } },
        { "yinede_m", new[] {
            "Mod, VISE kurulana kadar çalışmaz.\n\nYine de mod kurulsun mu?",
            "The mod will not work until VISE is installed.\n\nInstall the mod anyway?",
            "Die Mod funktioniert erst, wenn VISE installiert ist.\n\nMod trotzdem installieren?",
            "Le mod ne fonctionnera pas tant que VISE n'est pas installé.\n\nInstaller le mod quand même ?",
            "El mod no funcionará hasta que VISE esté instalado.\n\n¿Instalar el mod igualmente?",
            "O mod não funcionará até o VISE ser instalado.\n\nInstalar o mod mesmo assim?",
            "Мод не будет работать, пока не установлен VISE.\n\nВсё равно установить мод?",
            "在安装 VISE 之前，模组无法运行。\n\n仍要安装模组吗？" } },
        { "acik_b", new[] { "Oyun açık", "The game is running", "Das Spiel läuft", "Le jeu est ouvert", "El juego está abierto", "O jogo está aberto", "Игра запущена", "游戏正在运行" } },
        { "acik_m", new[] { "Oyunu kapatıp yeniden dene.", "Close the game and try again.", "Schließe das Spiel und versuche es erneut.", "Fermez le jeu et réessayez.", "Cierra el juego e inténtalo de nuevo.", "Feche o jogo e tente de novo.", "Закройте игру и повторите попытку.", "请关闭游戏后重试。" } },
        { "indiriliyor", new[] { "VISE {0} indiriliyor... %{1}", "Downloading VISE {0}... {1}%", "VISE {0} wird geladen... {1} %", "Téléchargement de VISE {0}... {1} %", "Descargando VISE {0}... {1} %", "Baixando VISE {0}... {1}%", "Загрузка VISE {0}... {1}%", "正在下载 VISE {0}... {1}%" } },
        { "kuruluyor", new[] { "İndirme doğrulandı. VISE kuruluyor...", "Download verified. Installing VISE...", "Download geprüft. VISE wird installiert...", "Téléchargement vérifié. Installation de VISE...", "Descarga verificada. Instalando VISE...", "Download verificado. Instalando o VISE...", "Загрузка проверена. Установка VISE...", "下载已验证。正在安装 VISE..." } },
        { "bekle", new[] { "VISE kuruluyor. Yarım kalmaması için bitmesini bekle.", "VISE is being installed. Please wait until it is done.", "VISE wird installiert. Bitte warte, bis es fertig ist.", "Installation de VISE en cours. Attendez la fin.", "VISE se está instalando. Espera a que termine.", "O VISE está sendo instalado. Aguarde terminar.", "VISE устанавливается. Дождитесь завершения.", "正在安装 VISE，请等待完成。" } },
        { "vise_tamam", new[] { "VISE {0} kuruldu.", "VISE {0} installed.", "VISE {0} installiert.", "VISE {0} installé.", "VISE {0} instalado.", "VISE {0} instalado.", "VISE {0} установлен.", "VISE {0} 已安装。" } },
        { "vise_olmadi", new[] { "VISE kurulamadı", "VISE could not be installed", "VISE konnte nicht installiert werden", "VISE n'a pas pu être installé", "No se pudo instalar VISE", "Não foi possível instalar o VISE", "Не удалось установить VISE", "无法安装 VISE" } },
        { "h_paket", new[] { "VISE paketi bulunamadı ya da beklenen gibi değil.", "The VISE package is missing or not as expected.", "Das VISE-Paket fehlt oder ist nicht wie erwartet.", "Le paquet VISE est absent ou inattendu.", "El paquete de VISE falta o no es el esperado.", "O pacote do VISE não existe ou não é o esperado.", "Пакет VISE отсутствует или не соответствует ожидаемому.", "VISE 安装包缺失或与预期不符。" } },
        { "h_imza", new[] { "VISE'ın yapımcı imzası doğrulanamadı. Güvenlik için indirilmedi.", "The publisher's signature of VISE could not be verified. For safety it was not downloaded.", "Die Signatur des VISE-Entwicklers konnte nicht geprüft werden. Zur Sicherheit wurde nichts geladen.", "La signature de l'auteur de VISE n'a pas pu être vérifiée. Rien n'a été téléchargé, par sécurité.", "No se pudo verificar la firma del autor de VISE. Por seguridad no se descargó.", "Não foi possível verificar a assinatura do autor do VISE. Por segurança, nada foi baixado.", "Не удалось проверить подпись автора VISE. В целях безопасности загрузка отменена.", "无法验证 VISE 发布者的签名。为安全起见，未下载。" } },
        { "h_ozet", new[] { "İndirilen VISE dosyası bozuk ya da değiştirilmiş. Hiçbir şey kurulmadı.", "The downloaded VISE file is damaged or was changed. Nothing was installed.", "Die geladene VISE-Datei ist beschädigt oder verändert. Nichts wurde installiert.", "Le fichier VISE téléchargé est endommagé ou modifié. Rien n'a été installé.", "El archivo de VISE descargado está dañado o modificado. No se instaló nada.", "O arquivo do VISE baixado está danificado ou alterado. Nada foi instalado.", "Скачанный файл VISE повреждён или изменён. Ничего не установлено.", "下载的 VISE 文件已损坏或被修改。未安装任何内容。" } },
        { "h_kod", new[] { "VISE kurucusu hata verdi ({0}).", "The VISE installer reported an error ({0}).", "Das VISE-Installationsprogramm meldete einen Fehler ({0}).", "L'installateur de VISE a signalé une erreur ({0}).", "El instalador de VISE dio un error ({0}).", "O instalador do VISE relatou um erro ({0}).", "Установщик VISE сообщил об ошибке ({0}).", "VISE 安装程序报告错误（{0}）。" } },
        { "h_sonuc", new[] { "Kurucu bitti ama VISE beklenen gibi kurulmadı.", "The installer finished, but VISE was not installed as expected.", "Das Installationsprogramm ist fertig, aber VISE wurde nicht wie erwartet installiert.", "L'installateur a terminé, mais VISE n'est pas installé comme prévu.", "El instalador terminó, pero VISE no quedó instalado como se esperaba.", "O instalador terminou, mas o VISE não foi instalado como esperado.", "Установщик завершил работу, но VISE установлен не так, как ожидалось.", "安装程序已结束，但 VISE 未按预期安装。" } },
        { "yazilamadi", new[] { "Dosya doğru yazılamadı: {0}", "The file could not be written correctly: {0}", "Die Datei konnte nicht richtig geschrieben werden: {0}", "Le fichier n'a pas été écrit correctement : {0}", "El archivo no se escribió bien: {0}", "O arquivo não foi gravado corretamente: {0}", "Файл записан с ошибкой: {0}", "文件写入不正确：{0}" } },
        { "mod_olmadi", new[] { "Kurulum tamamlanamadı", "Installation failed", "Installation fehlgeschlagen", "Échec de l'installation", "La instalación falló", "A instalação falhou", "Установка не удалась", "安装失败" } },
        { "mod_tamam", new[] { "{0} kuruldu", "{0} is installed", "{0} ist installiert", "{0} est installé", "{0} instalado", "{0} instalado", "{0}: установка завершена", "{0} 已安装" } },
        { "kaldir_b", new[] { "{0} kaldırılsın mı?", "Remove {0}?", "{0} entfernen?", "Supprimer {0} ?", "¿Quitar {0}?", "Remover {0}?", "Удалить {0}?", "要移除 {0} 吗？" } },
        { "kaldir_m", new[] { "Yalnızca bu modun dosyaları ve ayarı silinir. VISE ve diğer modların yerinde kalır.", "Only this mod's files and settings are deleted. VISE and your other mods stay.", "Nur die Dateien und Einstellungen dieser Mod werden gelöscht. VISE und deine anderen Mods bleiben.", "Seuls les fichiers et réglages de ce mod sont supprimés. VISE et vos autres mods restent.", "Solo se borran los archivos y ajustes de este mod. VISE y tus otros mods se quedan.", "Só os arquivos e ajustes deste mod são apagados. O VISE e seus outros mods ficam.", "Удаляются только файлы и настройки этого мода. VISE и другие моды останутся.", "仅删除此模组的文件和设置。VISE 和其他模组会保留。" } },
        { "kaldirildi", new[] { "{0} kaldırıldı.", "{0} was removed.", "{0} wurde entfernt.", "{0} a été supprimé.", "{0} se quitó.", "{0} foi removido.", "{0}: удаление завершено.", "{0} 已移除。" } },
        { "kaldirilamadi", new[] { "Kaldırılamadı", "Could not be removed", "Entfernen fehlgeschlagen", "Suppression impossible", "No se pudo quitar", "Não foi possível remover", "Не удалось удалить", "无法移除" } },
    };
}
