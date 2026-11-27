// Launcher texts in 26 languages. Every array has the keys of enum K, in order.
using System;
using System.Collections.Generic;
using System.Globalization;

enum K
{
    ChooseLang, Continue, Play, Stop, Starting, Running, Ready, GameFolder, Browse, NotFound,
    Borderless, Fps, Discord, DiscordId, SeriesX, OpenLog, Language, CheckUpdates, UpdateQuestion,
    Latest, UpdateFailed, Downloading, FirstRun, Closed, Error, PickFolder, OwnCopy, NoVictory,
    Options, CloseFirst, Update, Later, Count
}

static class Strings
{
    public class Lang
    {
        public string Code;
        public string Name;
        public string[] Text;
        public Lang(string code, string name, string[] text) { Code = code; Name = name; Text = text; }
    }

    public static readonly List<Lang> All = new List<Lang>();
    static Lang current;

    public static Lang Current { get { return current; } }

    public static string T(K key)
    {
        string[] t = (current ?? All[0]).Text;
        int i = (int)key;
        return i < t.Length ? t[i] : All[0].Text[i];
    }

    public static Lang Find(string code)
    {
        foreach (Lang l in All) if (string.Equals(l.Code, code, StringComparison.OrdinalIgnoreCase)) return l;
        return null;
    }

    public static void Use(string code)
    {
        current = Find(code) ?? All[0];
    }

    /// The language of Windows, if we have it.
    public static string Guess()
    {
        CultureInfo c = CultureInfo.CurrentUICulture;
        string name = c.Name.ToLowerInvariant();
        if (name == "pt-br") return "pt-BR";
        if (name.StartsWith("zh")) return (name.Contains("tw") || name.Contains("hk") || name.Contains("hant")) ? "zh-TW" : "zh-CN";
        string two = c.TwoLetterISOLanguageName;
        return Find(two) != null ? two : "en";
    }

    static void Add(string code, string name, params string[] text) { All.Add(new Lang(code, name, text)); }

    static Strings()
    {
        Add("en", "English",
            "Choose your language", "Continue", "PLAY", "STOP", "Starting...", "Running", "Ready", "Game folder", "Browse...",
            "game_scarlett_master.exe is not in this folder", "Borderless fullscreen", "FPS counter (F3 hides it)", "Show in Discord",
            "Discord Application ID", "Series X profile (uses more RAM)", "Open log", "Language", "Check for updates",
            "Version {0} is available (you have {1}). Update now?", "You have the latest version.", "Update failed: {0}",
            "Downloading update...", "The first start compiles shaders and can take a few minutes.", "The game closed.",
            "The game closed with an error. Open the log for details.", "Select the folder that contains game_scarlett_master.exe",
            "No game files included. You need your own copy.", "victory.exe was not found next to the launcher.", "OPTIONS",
            "Close the game before updating.", "Update", "Later");
        Add("es", "Español",
            "Elige tu idioma", "Continuar", "JUGAR", "DETENER", "Iniciando...", "En ejecución", "Listo", "Carpeta del juego", "Examinar...",
            "game_scarlett_master.exe no está en esta carpeta", "Pantalla completa sin bordes", "Contador de FPS (F3 lo oculta)", "Mostrar en Discord",
            "ID de aplicación de Discord", "Perfil Series X (usa más RAM)", "Abrir registro", "Idioma", "Buscar actualizaciones",
            "La versión {0} está disponible (tienes la {1}). ¿Actualizar ahora?", "Tienes la última versión.", "Error al actualizar: {0}",
            "Descargando actualización...", "El primer inicio compila shaders y puede tardar unos minutos.", "El juego se ha cerrado.",
            "El juego se cerró con un error. Abre el registro para ver detalles.", "Selecciona la carpeta que contiene game_scarlett_master.exe",
            "No incluye archivos del juego. Necesitas tu propia copia.", "No se encontró victory.exe junto al lanzador.", "OPCIONES",
            "Cierra el juego antes de actualizar.", "Actualizar", "Más tarde");
        Add("fr", "Français",
            "Choisissez votre langue", "Continuer", "JOUER", "ARRÊTER", "Démarrage...", "En cours", "Prêt", "Dossier du jeu", "Parcourir...",
            "game_scarlett_master.exe n'est pas dans ce dossier", "Plein écran sans bordure", "Compteur FPS (F3 le masque)", "Afficher sur Discord",
            "ID d'application Discord", "Profil Series X (plus de RAM)", "Ouvrir le journal", "Langue", "Rechercher des mises à jour",
            "La version {0} est disponible (vous avez la {1}). Mettre à jour maintenant ?", "Vous avez la dernière version.", "Échec de la mise à jour : {0}",
            "Téléchargement de la mise à jour...", "Le premier lancement compile les shaders et peut prendre quelques minutes.", "Le jeu s'est fermé.",
            "Le jeu s'est fermé avec une erreur. Ouvrez le journal pour plus de détails.", "Sélectionnez le dossier qui contient game_scarlett_master.exe",
            "Aucun fichier du jeu inclus. Il vous faut votre propre copie.", "victory.exe est introuvable à côté du lanceur.", "OPTIONS",
            "Fermez le jeu avant la mise à jour.", "Mettre à jour", "Plus tard");
        Add("de", "Deutsch",
            "Sprache wählen", "Weiter", "SPIELEN", "STOPP", "Wird gestartet...", "Läuft", "Bereit", "Spielordner", "Durchsuchen...",
            "game_scarlett_master.exe ist nicht in diesem Ordner", "Randloses Vollbild", "FPS-Anzeige (F3 blendet aus)", "In Discord anzeigen",
            "Discord-Anwendungs-ID", "Series-X-Profil (mehr RAM)", "Protokoll öffnen", "Sprache", "Nach Updates suchen",
            "Version {0} ist verfügbar (du hast {1}). Jetzt aktualisieren?", "Du hast die neueste Version.", "Update fehlgeschlagen: {0}",
            "Update wird heruntergeladen...", "Der erste Start kompiliert Shader und kann einige Minuten dauern.", "Das Spiel wurde beendet.",
            "Das Spiel wurde mit einem Fehler beendet. Details im Protokoll.", "Wähle den Ordner mit game_scarlett_master.exe",
            "Keine Spieldateien enthalten. Du brauchst deine eigene Kopie.", "victory.exe wurde neben dem Launcher nicht gefunden.", "OPTIONEN",
            "Schließe das Spiel vor dem Update.", "Aktualisieren", "Später");
        Add("it", "Italiano",
            "Scegli la lingua", "Continua", "GIOCA", "FERMA", "Avvio...", "In esecuzione", "Pronto", "Cartella del gioco", "Sfoglia...",
            "game_scarlett_master.exe non è in questa cartella", "Schermo intero senza bordi", "Contatore FPS (F3 lo nasconde)", "Mostra su Discord",
            "ID applicazione Discord", "Profilo Series X (più RAM)", "Apri registro", "Lingua", "Cerca aggiornamenti",
            "È disponibile la versione {0} (hai la {1}). Aggiornare ora?", "Hai l'ultima versione.", "Aggiornamento non riuscito: {0}",
            "Download dell'aggiornamento...", "Il primo avvio compila gli shader e può richiedere alcuni minuti.", "Il gioco si è chiuso.",
            "Il gioco si è chiuso con un errore. Apri il registro per i dettagli.", "Seleziona la cartella che contiene game_scarlett_master.exe",
            "Nessun file del gioco incluso. Serve la tua copia.", "victory.exe non trovato accanto al launcher.", "OPZIONI",
            "Chiudi il gioco prima di aggiornare.", "Aggiorna", "Più tardi");
        Add("pt", "Português",
            "Escolha o seu idioma", "Continuar", "JOGAR", "PARAR", "A iniciar...", "Em execução", "Pronto", "Pasta do jogo", "Procurar...",
            "game_scarlett_master.exe não está nesta pasta", "Ecrã inteiro sem margens", "Contador de FPS (F3 oculta)", "Mostrar no Discord",
            "ID da aplicação Discord", "Perfil Series X (usa mais RAM)", "Abrir registo", "Idioma", "Procurar atualizações",
            "A versão {0} está disponível (tem a {1}). Atualizar agora?", "Tem a versão mais recente.", "Falha na atualização: {0}",
            "A transferir atualização...", "O primeiro arranque compila shaders e pode demorar alguns minutos.", "O jogo fechou.",
            "O jogo fechou com um erro. Abra o registo para ver detalhes.", "Selecione a pasta que contém game_scarlett_master.exe",
            "Não inclui ficheiros do jogo. Precisa da sua própria cópia.", "victory.exe não foi encontrado junto ao launcher.", "OPÇÕES",
            "Feche o jogo antes de atualizar.", "Atualizar", "Mais tarde");
        Add("pt-BR", "Português (Brasil)",
            "Escolha seu idioma", "Continuar", "JOGAR", "PARAR", "Iniciando...", "Em execução", "Pronto", "Pasta do jogo", "Procurar...",
            "game_scarlett_master.exe não está nesta pasta", "Tela cheia sem bordas", "Contador de FPS (F3 oculta)", "Mostrar no Discord",
            "ID do aplicativo Discord", "Perfil Series X (usa mais RAM)", "Abrir log", "Idioma", "Verificar atualizações",
            "A versão {0} está disponível (você tem a {1}). Atualizar agora?", "Você tem a versão mais recente.", "Falha na atualização: {0}",
            "Baixando atualização...", "A primeira inicialização compila shaders e pode levar alguns minutos.", "O jogo foi fechado.",
            "O jogo fechou com um erro. Abra o log para ver detalhes.", "Selecione a pasta que contém game_scarlett_master.exe",
            "Nenhum arquivo do jogo incluído. Você precisa da sua própria cópia.", "victory.exe não foi encontrado ao lado do launcher.", "OPÇÕES",
            "Feche o jogo antes de atualizar.", "Atualizar", "Mais tarde");
        Add("ru", "Русский",
            "Выберите язык", "Продолжить", "ИГРАТЬ", "СТОП", "Запуск...", "Запущено", "Готово", "Папка игры", "Обзор...",
            "В этой папке нет game_scarlett_master.exe", "Полноэкранный режим без рамки", "Счётчик FPS (F3 скрывает)", "Показывать в Discord",
            "ID приложения Discord", "Профиль Series X (больше ОЗУ)", "Открыть журнал", "Язык", "Проверить обновления",
            "Доступна версия {0} (у вас {1}). Обновить сейчас?", "У вас последняя версия.", "Ошибка обновления: {0}",
            "Загрузка обновления...", "Первый запуск компилирует шейдеры и может занять несколько минут.", "Игра закрыта.",
            "Игра закрылась с ошибкой. Подробности в журнале.", "Выберите папку с game_scarlett_master.exe",
            "Файлы игры не включены. Нужна ваша собственная копия.", "victory.exe не найден рядом с лаунчером.", "НАСТРОЙКИ",
            "Закройте игру перед обновлением.", "Обновить", "Позже");
        Add("uk", "Українська",
            "Оберіть мову", "Продовжити", "ГРАТИ", "СТОП", "Запуск...", "Запущено", "Готово", "Тека гри", "Огляд...",
            "У цій теці немає game_scarlett_master.exe", "Повноекранний режим без рамки", "Лічильник FPS (F3 приховує)", "Показувати в Discord",
            "ID застосунку Discord", "Профіль Series X (більше ОЗП)", "Відкрити журнал", "Мова", "Перевірити оновлення",
            "Доступна версія {0} (у вас {1}). Оновити зараз?", "У вас остання версія.", "Помилка оновлення: {0}",
            "Завантаження оновлення...", "Перший запуск компілює шейдери й може тривати кілька хвилин.", "Гру закрито.",
            "Гра закрилася з помилкою. Подробиці в журналі.", "Оберіть теку з game_scarlett_master.exe",
            "Файли гри не включено. Потрібна ваша власна копія.", "victory.exe не знайдено поруч із лаунчером.", "НАЛАШТУВАННЯ",
            "Закрийте гру перед оновленням.", "Оновити", "Пізніше");
        Add("pl", "Polski",
            "Wybierz język", "Dalej", "GRAJ", "STOP", "Uruchamianie...", "Uruchomiona", "Gotowe", "Folder gry", "Przeglądaj...",
            "W tym folderze nie ma game_scarlett_master.exe", "Pełny ekran bez ramek", "Licznik FPS (F3 ukrywa)", "Pokaż w Discordzie",
            "ID aplikacji Discord", "Profil Series X (więcej RAM)", "Otwórz dziennik", "Język", "Sprawdź aktualizacje",
            "Dostępna jest wersja {0} (masz {1}). Zaktualizować teraz?", "Masz najnowszą wersję.", "Aktualizacja nie powiodła się: {0}",
            "Pobieranie aktualizacji...", "Pierwsze uruchomienie kompiluje shadery i może potrwać kilka minut.", "Gra została zamknięta.",
            "Gra zamknęła się z błędem. Szczegóły w dzienniku.", "Wybierz folder zawierający game_scarlett_master.exe",
            "Brak plików gry. Potrzebujesz własnej kopii.", "Nie znaleziono victory.exe obok launchera.", "OPCJE",
            "Zamknij grę przed aktualizacją.", "Aktualizuj", "Później");
        Add("nl", "Nederlands",
            "Kies je taal", "Doorgaan", "SPELEN", "STOPPEN", "Starten...", "Actief", "Klaar", "Spelmap", "Bladeren...",
            "game_scarlett_master.exe staat niet in deze map", "Randloos volledig scherm", "FPS-teller (F3 verbergt)", "Tonen in Discord",
            "Discord-applicatie-ID", "Series X-profiel (meer RAM)", "Logboek openen", "Taal", "Zoeken naar updates",
            "Versie {0} is beschikbaar (je hebt {1}). Nu bijwerken?", "Je hebt de nieuwste versie.", "Bijwerken mislukt: {0}",
            "Update downloaden...", "De eerste start compileert shaders en kan enkele minuten duren.", "Het spel is gesloten.",
            "Het spel is gesloten met een fout. Open het logboek voor details.", "Selecteer de map met game_scarlett_master.exe",
            "Geen spelbestanden inbegrepen. Je hebt je eigen kopie nodig.", "victory.exe niet gevonden naast de launcher.", "OPTIES",
            "Sluit het spel voordat je bijwerkt.", "Bijwerken", "Later");
        Add("tr", "Türkçe",
            "Dilinizi seçin", "Devam", "OYNA", "DURDUR", "Başlatılıyor...", "Çalışıyor", "Hazır", "Oyun klasörü", "Gözat...",
            "game_scarlett_master.exe bu klasörde değil", "Kenarlıksız tam ekran", "FPS sayacı (F3 gizler)", "Discord'da göster",
            "Discord Uygulama Kimliği", "Series X profili (daha fazla RAM)", "Günlüğü aç", "Dil", "Güncellemeleri denetle",
            "{0} sürümü mevcut (sizdeki {1}). Şimdi güncellensin mi?", "En son sürüme sahipsiniz.", "Güncelleme başarısız: {0}",
            "Güncelleme indiriliyor...", "İlk başlatma gölgelendiricileri derler ve birkaç dakika sürebilir.", "Oyun kapandı.",
            "Oyun bir hatayla kapandı. Ayrıntılar için günlüğü açın.", "game_scarlett_master.exe dosyasını içeren klasörü seçin",
            "Oyun dosyaları dahil değildir. Kendi kopyanız gerekir.", "victory.exe başlatıcının yanında bulunamadı.", "SEÇENEKLER",
            "Güncellemeden önce oyunu kapatın.", "Güncelle", "Sonra");
        Add("ar", "العربية",
            "اختر لغتك", "متابعة", "العب", "إيقاف", "جارٍ البدء...", "قيد التشغيل", "جاهز", "مجلد اللعبة", "استعراض...",
            "الملف game_scarlett_master.exe غير موجود في هذا المجلد", "ملء الشاشة بلا حواف", "عداد الإطارات (F3 لإخفائه)", "الإظهار في Discord",
            "معرّف تطبيق Discord", "ملف Series X (ذاكرة أكثر)", "فتح السجل", "اللغة", "التحقق من التحديثات",
            "الإصدار {0} متاح (لديك {1}). هل تريد التحديث الآن؟", "لديك أحدث إصدار.", "فشل التحديث: {0}",
            "جارٍ تنزيل التحديث...", "التشغيل الأول يُترجم المظللات وقد يستغرق بضع دقائق.", "أُغلقت اللعبة.",
            "أُغلقت اللعبة بسبب خطأ. افتح السجل للتفاصيل.", "اختر المجلد الذي يحتوي على game_scarlett_master.exe",
            "لا يتضمن ملفات اللعبة. تحتاج إلى نسختك الخاصة.", "لم يُعثر على victory.exe بجانب المشغّل.", "الخيارات",
            "أغلق اللعبة قبل التحديث.", "تحديث", "لاحقًا");
        Add("zh-CN", "简体中文",
            "选择语言", "继续", "开始游戏", "停止", "正在启动...", "运行中", "就绪", "游戏文件夹", "浏览...",
            "此文件夹中没有 game_scarlett_master.exe", "无边框全屏", "FPS 计数器（F3 隐藏）", "在 Discord 中显示",
            "Discord 应用 ID", "Series X 配置（占用更多内存）", "打开日志", "语言", "检查更新",
            "有新版本 {0}（当前 {1}）。现在更新吗？", "已是最新版本。", "更新失败：{0}",
            "正在下载更新...", "首次启动需要编译着色器，可能需要几分钟。", "游戏已关闭。",
            "游戏因错误关闭。请打开日志查看详情。", "选择包含 game_scarlett_master.exe 的文件夹",
            "不包含游戏文件。你需要自己的游戏副本。", "在启动器旁未找到 victory.exe。", "选项",
            "更新前请先关闭游戏。", "更新", "稍后");
        Add("zh-TW", "繁體中文",
            "選擇語言", "繼續", "開始遊戲", "停止", "正在啟動...", "執行中", "就緒", "遊戲資料夾", "瀏覽...",
            "此資料夾中沒有 game_scarlett_master.exe", "無邊框全螢幕", "FPS 計數器（F3 隱藏）", "在 Discord 中顯示",
            "Discord 應用程式 ID", "Series X 設定檔（使用更多記憶體）", "開啟記錄", "語言", "檢查更新",
            "有新版本 {0}（目前 {1}）。立即更新嗎？", "已是最新版本。", "更新失敗：{0}",
            "正在下載更新...", "首次啟動需要編譯著色器，可能需要幾分鐘。", "遊戲已關閉。",
            "遊戲因錯誤關閉。請開啟記錄查看詳情。", "選擇包含 game_scarlett_master.exe 的資料夾",
            "不包含遊戲檔案。你需要自己的遊戲副本。", "在啟動器旁找不到 victory.exe。", "選項",
            "更新前請先關閉遊戲。", "更新", "稍後");
        Add("ja", "日本語",
            "言語を選択", "続行", "プレイ", "停止", "起動中...", "実行中", "準備完了", "ゲームフォルダー", "参照...",
            "このフォルダーに game_scarlett_master.exe がありません", "ボーダーレス全画面", "FPS カウンター（F3 で非表示）", "Discord に表示",
            "Discord アプリケーション ID", "Series X プロファイル（RAM 使用量増）", "ログを開く", "言語", "アップデートを確認",
            "バージョン {0} が利用可能です（現在 {1}）。今すぐ更新しますか？", "最新バージョンです。", "更新に失敗しました: {0}",
            "アップデートをダウンロード中...", "初回起動時はシェーダーをコンパイルするため数分かかることがあります。", "ゲームが終了しました。",
            "ゲームがエラーで終了しました。詳細はログを確認してください。", "game_scarlett_master.exe があるフォルダーを選択してください",
            "ゲームファイルは含まれていません。ご自身のコピーが必要です。", "ランチャーの横に victory.exe が見つかりません。", "オプション",
            "更新する前にゲームを終了してください。", "更新", "後で");
        Add("ko", "한국어",
            "언어 선택", "계속", "플레이", "중지", "시작 중...", "실행 중", "준비됨", "게임 폴더", "찾아보기...",
            "이 폴더에 game_scarlett_master.exe가 없습니다", "테두리 없는 전체 화면", "FPS 카운터 (F3으로 숨김)", "Discord에 표시",
            "Discord 애플리케이션 ID", "Series X 프로필 (RAM 더 사용)", "로그 열기", "언어", "업데이트 확인",
            "버전 {0}을(를) 사용할 수 있습니다 (현재 {1}). 지금 업데이트할까요?", "최신 버전입니다.", "업데이트 실패: {0}",
            "업데이트 다운로드 중...", "첫 실행 시 셰이더를 컴파일하므로 몇 분 걸릴 수 있습니다.", "게임이 종료되었습니다.",
            "게임이 오류로 종료되었습니다. 자세한 내용은 로그를 확인하세요.", "game_scarlett_master.exe가 있는 폴더를 선택하세요",
            "게임 파일은 포함되어 있지 않습니다. 본인 소유의 사본이 필요합니다.", "런처 옆에서 victory.exe를 찾을 수 없습니다.", "옵션",
            "업데이트하기 전에 게임을 종료하세요.", "업데이트", "나중에");
        Add("hi", "हिन्दी",
            "अपनी भाषा चुनें", "जारी रखें", "खेलें", "रोकें", "शुरू हो रहा है...", "चल रहा है", "तैयार", "गेम फ़ोल्डर", "ब्राउज़ करें...",
            "इस फ़ोल्डर में game_scarlett_master.exe नहीं है", "बॉर्डरलेस फ़ुलस्क्रीन", "FPS काउंटर (F3 से छिपाएँ)", "Discord में दिखाएँ",
            "Discord ऐप्लिकेशन ID", "Series X प्रोफ़ाइल (अधिक RAM)", "लॉग खोलें", "भाषा", "अपडेट जाँचें",
            "संस्करण {0} उपलब्ध है (आपके पास {1} है)। अभी अपडेट करें?", "आपके पास नवीनतम संस्करण है।", "अपडेट विफल: {0}",
            "अपडेट डाउनलोड हो रहा है...", "पहली बार शुरू करने पर शेडर कंपाइल होते हैं और कुछ मिनट लग सकते हैं।", "गेम बंद हो गया।",
            "गेम एक त्रुटि के साथ बंद हुआ। विवरण के लिए लॉग खोलें।", "game_scarlett_master.exe वाला फ़ोल्डर चुनें",
            "गेम फ़ाइलें शामिल नहीं हैं। आपको अपनी कॉपी चाहिए।", "लॉन्चर के पास victory.exe नहीं मिला।", "विकल्प",
            "अपडेट करने से पहले गेम बंद करें।", "अपडेट करें", "बाद में");
        Add("id", "Bahasa Indonesia",
            "Pilih bahasa", "Lanjut", "MAINKAN", "HENTIKAN", "Memulai...", "Berjalan", "Siap", "Folder game", "Telusuri...",
            "game_scarlett_master.exe tidak ada di folder ini", "Layar penuh tanpa bingkai", "Penghitung FPS (F3 menyembunyikan)", "Tampilkan di Discord",
            "ID Aplikasi Discord", "Profil Series X (RAM lebih banyak)", "Buka log", "Bahasa", "Periksa pembaruan",
            "Versi {0} tersedia (Anda memakai {1}). Perbarui sekarang?", "Anda memakai versi terbaru.", "Pembaruan gagal: {0}",
            "Mengunduh pembaruan...", "Saat pertama dijalankan, shader dikompilasi dan bisa memakan beberapa menit.", "Game ditutup.",
            "Game tertutup karena galat. Buka log untuk detail.", "Pilih folder yang berisi game_scarlett_master.exe",
            "Tidak termasuk file game. Anda perlu salinan sendiri.", "victory.exe tidak ditemukan di samping launcher.", "OPSI",
            "Tutup game sebelum memperbarui.", "Perbarui", "Nanti");
        Add("vi", "Tiếng Việt",
            "Chọn ngôn ngữ", "Tiếp tục", "CHƠI", "DỪNG", "Đang khởi động...", "Đang chạy", "Sẵn sàng", "Thư mục game", "Duyệt...",
            "Không có game_scarlett_master.exe trong thư mục này", "Toàn màn hình không viền", "Bộ đếm FPS (F3 để ẩn)", "Hiển thị trên Discord",
            "ID ứng dụng Discord", "Cấu hình Series X (dùng nhiều RAM hơn)", "Mở nhật ký", "Ngôn ngữ", "Kiểm tra cập nhật",
            "Đã có phiên bản {0} (bạn đang dùng {1}). Cập nhật ngay?", "Bạn đang dùng phiên bản mới nhất.", "Cập nhật thất bại: {0}",
            "Đang tải bản cập nhật...", "Lần chạy đầu tiên sẽ biên dịch shader và có thể mất vài phút.", "Game đã đóng.",
            "Game đã đóng do lỗi. Mở nhật ký để xem chi tiết.", "Chọn thư mục chứa game_scarlett_master.exe",
            "Không kèm tệp game. Bạn cần bản sao của riêng mình.", "Không tìm thấy victory.exe cạnh trình khởi chạy.", "TÙY CHỌN",
            "Hãy đóng game trước khi cập nhật.", "Cập nhật", "Để sau");
        Add("th", "ไทย",
            "เลือกภาษา", "ดำเนินการต่อ", "เล่น", "หยุด", "กำลังเริ่ม...", "กำลังทำงาน", "พร้อม", "โฟลเดอร์เกม", "เรียกดู...",
            "ไม่มี game_scarlett_master.exe ในโฟลเดอร์นี้", "เต็มจอแบบไร้ขอบ", "ตัวนับ FPS (F3 เพื่อซ่อน)", "แสดงใน Discord",
            "Application ID ของ Discord", "โปรไฟล์ Series X (ใช้ RAM มากขึ้น)", "เปิดบันทึก", "ภาษา", "ตรวจหาอัปเดต",
            "มีเวอร์ชัน {0} แล้ว (คุณใช้ {1}) อัปเดตตอนนี้หรือไม่?", "คุณใช้เวอร์ชันล่าสุดแล้ว", "อัปเดตไม่สำเร็จ: {0}",
            "กำลังดาวน์โหลดอัปเดต...", "การเริ่มครั้งแรกจะคอมไพล์เชเดอร์และอาจใช้เวลาหลายนาที", "เกมปิดแล้ว",
            "เกมปิดเพราะเกิดข้อผิดพลาด เปิดบันทึกเพื่อดูรายละเอียด", "เลือกโฟลเดอร์ที่มี game_scarlett_master.exe",
            "ไม่มีไฟล์เกมรวมอยู่ คุณต้องมีสำเนาของคุณเอง", "ไม่พบ victory.exe ข้างตัวเปิดเกม", "ตัวเลือก",
            "ปิดเกมก่อนอัปเดต", "อัปเดต", "ภายหลัง");
        Add("sv", "Svenska",
            "Välj språk", "Fortsätt", "SPELA", "STOPPA", "Startar...", "Körs", "Redo", "Spelmapp", "Bläddra...",
            "game_scarlett_master.exe finns inte i den här mappen", "Kantlös helskärm", "FPS-räknare (F3 döljer)", "Visa i Discord",
            "Discord-applikations-ID", "Series X-profil (mer RAM)", "Öppna logg", "Språk", "Sök efter uppdateringar",
            "Version {0} finns (du har {1}). Uppdatera nu?", "Du har den senaste versionen.", "Uppdateringen misslyckades: {0}",
            "Laddar ner uppdatering...", "Första starten kompilerar shaders och kan ta några minuter.", "Spelet stängdes.",
            "Spelet stängdes med ett fel. Öppna loggen för detaljer.", "Välj mappen som innehåller game_scarlett_master.exe",
            "Inga spelfiler ingår. Du behöver en egen kopia.", "victory.exe hittades inte bredvid startprogrammet.", "ALTERNATIV",
            "Stäng spelet innan du uppdaterar.", "Uppdatera", "Senare");
        Add("cs", "Čeština",
            "Vyberte jazyk", "Pokračovat", "HRÁT", "ZASTAVIT", "Spouštění...", "Běží", "Připraveno", "Složka hry", "Procházet...",
            "V této složce není game_scarlett_master.exe", "Celá obrazovka bez okrajů", "Počítadlo FPS (F3 skryje)", "Zobrazit v Discordu",
            "ID aplikace Discord", "Profil Series X (více RAM)", "Otevřít protokol", "Jazyk", "Zkontrolovat aktualizace",
            "Je dostupná verze {0} (máte {1}). Aktualizovat nyní?", "Máte nejnovější verzi.", "Aktualizace selhala: {0}",
            "Stahování aktualizace...", "První spuštění kompiluje shadery a může trvat několik minut.", "Hra byla ukončena.",
            "Hra skončila s chybou. Podrobnosti najdete v protokolu.", "Vyberte složku obsahující game_scarlett_master.exe",
            "Neobsahuje soubory hry. Potřebujete vlastní kopii.", "Vedle spouštěče nebyl nalezen victory.exe.", "MOŽNOSTI",
            "Před aktualizací hru zavřete.", "Aktualizovat", "Později");
        Add("ro", "Română",
            "Alege limba", "Continuă", "JOACĂ", "OPREȘTE", "Se pornește...", "Rulează", "Gata", "Folderul jocului", "Răsfoiește...",
            "game_scarlett_master.exe nu se află în acest folder", "Ecran complet fără margini", "Contor FPS (F3 îl ascunde)", "Afișează în Discord",
            "ID aplicație Discord", "Profil Series X (mai multă RAM)", "Deschide jurnalul", "Limbă", "Caută actualizări",
            "Versiunea {0} este disponibilă (ai {1}). Actualizezi acum?", "Ai cea mai nouă versiune.", "Actualizarea a eșuat: {0}",
            "Se descarcă actualizarea...", "Prima pornire compilează shaderele și poate dura câteva minute.", "Jocul s-a închis.",
            "Jocul s-a închis cu o eroare. Deschide jurnalul pentru detalii.", "Selectează folderul care conține game_scarlett_master.exe",
            "Nu include fișierele jocului. Ai nevoie de propria copie.", "victory.exe nu a fost găsit lângă lansator.", "OPȚIUNI",
            "Închide jocul înainte de actualizare.", "Actualizează", "Mai târziu");
        Add("hu", "Magyar",
            "Válassz nyelvet", "Tovább", "JÁTÉK", "LEÁLLÍTÁS", "Indítás...", "Fut", "Kész", "Játékmappa", "Tallózás...",
            "Ebben a mappában nincs game_scarlett_master.exe", "Keret nélküli teljes képernyő", "FPS-számláló (F3 elrejti)", "Megjelenítés Discordon",
            "Discord-alkalmazásazonosító", "Series X-profil (több RAM)", "Napló megnyitása", "Nyelv", "Frissítések keresése",
            "Elérhető a(z) {0} verzió (neked {1} van). Frissítesz most?", "A legújabb verzió van telepítve.", "A frissítés sikertelen: {0}",
            "Frissítés letöltése...", "Az első indítás shadereket fordít, és néhány percig tarthat.", "A játék bezárult.",
            "A játék hibával zárult be. A részleteket a naplóban találod.", "Válaszd ki a game_scarlett_master.exe-t tartalmazó mappát",
            "Játékfájlokat nem tartalmaz. Saját példány szükséges.", "A victory.exe nem található az indító mellett.", "BEÁLLÍTÁSOK",
            "Frissítés előtt zárd be a játékot.", "Frissítés", "Később");
        Add("el", "Ελληνικά",
            "Επιλέξτε γλώσσα", "Συνέχεια", "ΠΑΙΞΕ", "ΔΙΑΚΟΠΗ", "Εκκίνηση...", "Εκτελείται", "Έτοιμο", "Φάκελος παιχνιδιού", "Αναζήτηση...",
            "Το game_scarlett_master.exe δεν υπάρχει σε αυτόν τον φάκελο", "Πλήρης οθόνη χωρίς πλαίσιο", "Μετρητής FPS (το F3 τον κρύβει)", "Εμφάνιση στο Discord",
            "Αναγνωριστικό εφαρμογής Discord", "Προφίλ Series X (περισσότερη RAM)", "Άνοιγμα αρχείου καταγραφής", "Γλώσσα", "Έλεγχος για ενημερώσεις",
            "Η έκδοση {0} είναι διαθέσιμη (έχετε την {1}). Ενημέρωση τώρα;", "Έχετε την τελευταία έκδοση.", "Η ενημέρωση απέτυχε: {0}",
            "Λήψη ενημέρωσης...", "Η πρώτη εκκίνηση μεταγλωττίζει shaders και μπορεί να διαρκέσει λίγα λεπτά.", "Το παιχνίδι έκλεισε.",
            "Το παιχνίδι έκλεισε με σφάλμα. Ανοίξτε το αρχείο καταγραφής.", "Επιλέξτε τον φάκελο που περιέχει το game_scarlett_master.exe",
            "Δεν περιλαμβάνονται αρχεία παιχνιδιού. Χρειάζεστε δικό σας αντίγραφο.", "Το victory.exe δεν βρέθηκε δίπλα στον εκκινητή.", "ΕΠΙΛΟΓΕΣ",
            "Κλείστε το παιχνίδι πριν την ενημέρωση.", "Ενημέρωση", "Αργότερα");
    }
}
