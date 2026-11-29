// Launcher texts in 26 languages. Every array has the keys of enum K, in order.
using System;
using System.Collections.Generic;
using System.Globalization;

enum K
{
    ChooseLang, Continue, Play, Stop, Starting, Running, Ready, GameFolder, Browse, NotFound,
    Borderless, Fps, Discord, DiscordId, SeriesX, OpenLog, Language, CheckUpdates, UpdateQuestion,
    Latest, UpdateFailed, Downloading, FirstRun, Closed, Error, PickFolder, OwnCopy, NoVictory,
    Options, CloseFirst, Update, Later, StartFailed, NoAvx2, Graphics, PresetPerf, PresetBalanced, PresetXbox, PresetRt, FpsLimit, LimitGame, NotePerf, NoteBalanced, NoteXbox, NoteRt, Estimate, LowRam, MoreSettings, SecDisplay, SecImage, SecInput, SecLauncher, Default, On, Off, Low, Medium, High, OutputSize, RealFullscreen, Smoothing, GameOwn, RenderScale, Reflections, WaterOnly, AllOf, NoneOf, Light, LightFlat, LightDynamic, NightLight, ShaderWait, FewerStutters, LessPopIn, Priority, PrioNormal, FastCores, MoreThreads, EcoMode, TextureMem, Controller, PadsCombined, PadsSeparate, KeyboardOnly, OnPlay, DoNothing, MinimizeIt, LogLevel, WarnOnly, ErrorsOnly, ClearCache, ClearCacheAsk, CacheCleared, ResetAll, ClickHint, DiscordOptional, Count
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
            "Close the game before updating.", "Update", "Later",
            "The game could not start:\n\n{0}", "This processor does not have AVX2, which Xbox Series games need, so it cannot run the game (for example Intel Xeon E5 v1/v2, Core 2nd/3rd gen, AMD FX).",
            "Graphics", "Performance", "Balanced", "Xbox look", "Ray tracing", "FPS limit", "30 (game)", "Series S profile, flat light. Fastest (~25 fps).", "Series S with the Xbox-style light (~23 fps).", "Series X, closest to the console (~20 fps, more RAM).", "Ray tracing as on Series X. Very slow (~10 fps).", "On your PC: about {0} fps (estimate).", "Not enough RAM for this mode: expect stutters.",
            "More settings", "DISPLAY", "IMAGE", "CONTROLS", "LAUNCHER", "Default", "On", "Off", "Low", "Medium", "High", "Output size", "Real fullscreen", "Smoothing", "Game's own", "Render scale", "Reflections", "Water only", "All", "None", "Light", "Flat", "Dynamic", "Night light", "Shader wait", "Fewer stutters", "Less pop-in", "Priority", "Normal", "Fast cores", "More threads", "Efficiency mode", "Texture memory", "Controller", "Combined", "Separate", "Keyboard only", "When playing", "Do nothing", "Minimize", "Log", "Warnings only", "Errors only", "Clear shader cache", "Delete the shader cache? The next start compiles shaders again (a few minutes).", "Shader cache deleted.", "Reset", "Click to change, right click to go back. Applies the next time you play. Render scale: Xbox look and Ray tracing only.", "Own Discord app ID (optional)");
        Add("es", "Español",
            "Elige tu idioma", "Continuar", "JUGAR", "DETENER", "Iniciando...", "En ejecución", "Listo", "Carpeta del juego", "Examinar...",
            "game_scarlett_master.exe no está en esta carpeta", "Pantalla completa sin bordes", "Contador de FPS (F3 lo oculta)", "Mostrar en Discord",
            "ID de aplicación de Discord", "Perfil Series X (usa más RAM)", "Abrir registro", "Idioma", "Buscar actualizaciones",
            "La versión {0} está disponible (tienes la {1}). ¿Actualizar ahora?", "Tienes la última versión.", "Error al actualizar: {0}",
            "Descargando actualización...", "El primer inicio compila shaders y puede tardar unos minutos.", "El juego se ha cerrado.",
            "El juego se cerró con un error. Abre el registro para ver detalles.", "Selecciona la carpeta que contiene game_scarlett_master.exe",
            "No incluye archivos del juego. Necesitas tu propia copia.", "No se encontró victory.exe junto al lanzador.", "OPCIONES",
            "Cierra el juego antes de actualizar.", "Actualizar", "Más tarde",
            "El juego no pudo arrancar:\n\n{0}", "Este procesador no tiene AVX2, que los juegos de Xbox Series necesitan, así que no puede ejecutar el juego (por ejemplo Intel Xeon E5 v1/v2, Core de 2.ª/3.ª generación, AMD FX).",
            "Gráficos", "Rendimiento", "Equilibrado", "Aspecto Xbox", "Ray tracing", "Límite de FPS", "30 (juego)", "Perfil Series S, luz plana. El más rápido (~25 fps).", "Series S con la luz estilo Xbox (~23 fps).", "Series X, lo más parecido a la consola (~20 fps, más RAM).", "Ray tracing como en Series X. Muy lento (~10 fps).", "En tu PC: unos {0} fps (aproximado).", "Poca RAM para este modo: habrá tirones.",
            "Más ajustes", "PANTALLA", "IMAGEN", "CONTROLES", "LANZADOR", "Por defecto", "Sí", "No", "Bajo", "Medio", "Alto", "Resolución", "Pantalla completa real", "Suavizado", "El del juego", "Escala de render", "Reflejos", "Solo agua", "Todos", "Ninguno", "Luz", "Plana", "Dinámica", "Luz de noche", "Espera de shaders", "Menos tirones", "Menos pop-in", "Prioridad", "Normal", "Núcleos rápidos", "Más hilos", "Modo eficiencia", "Memoria de texturas", "Mando", "Combinados", "Separados", "Solo teclado", "Al jugar", "No hacer nada", "Minimizar", "Registro", "Solo avisos", "Solo errores", "Borrar caché de shaders", "¿Borrar la caché de shaders? El próximo inicio volverá a compilarlos (unos minutos).", "Caché de shaders borrada.", "Restablecer", "Clic para cambiar, clic derecho para volver. Se aplica la próxima vez que juegues. Escala de render: solo Aspecto Xbox y Ray tracing.", "ID de app de Discord propia (opcional)");
        Add("fr", "Français",
            "Choisissez votre langue", "Continuer", "JOUER", "ARRÊTER", "Démarrage...", "En cours", "Prêt", "Dossier du jeu", "Parcourir...",
            "game_scarlett_master.exe n'est pas dans ce dossier", "Plein écran sans bordure", "Compteur FPS (F3 le masque)", "Afficher sur Discord",
            "ID d'application Discord", "Profil Series X (plus de RAM)", "Ouvrir le journal", "Langue", "Rechercher des mises à jour",
            "La version {0} est disponible (vous avez la {1}). Mettre à jour maintenant ?", "Vous avez la dernière version.", "Échec de la mise à jour : {0}",
            "Téléchargement de la mise à jour...", "Le premier lancement compile les shaders et peut prendre quelques minutes.", "Le jeu s'est fermé.",
            "Le jeu s'est fermé avec une erreur. Ouvrez le journal pour plus de détails.", "Sélectionnez le dossier qui contient game_scarlett_master.exe",
            "Aucun fichier du jeu inclus. Il vous faut votre propre copie.", "victory.exe est introuvable à côté du lanceur.", "OPTIONS",
            "Fermez le jeu avant la mise à jour.", "Mettre à jour", "Plus tard",
            "Le jeu n'a pas pu démarrer :\n\n{0}", "Ce processeur ne prend pas en charge l'AVX2, nécessaire aux jeux Xbox Series : il ne peut pas lancer le jeu (par exemple Intel Xeon E5 v1/v2, Core 2e/3e génération, AMD FX).",
            "Graphismes", "Performances", "Équilibré", "Look Xbox", "Ray tracing", "Limite FPS", "30 (jeu)", "Profil Series S, lumière plate. Le plus rapide (~25 fps).", "Series S avec l'éclairage façon Xbox (~23 fps).", "Series X, le plus proche de la console (~20 fps, plus de RAM).", "Ray tracing comme sur Series X. Très lent (~10 fps).", "Sur votre PC : environ {0} fps (estimation).", "Pas assez de RAM pour ce mode : saccades à prévoir.",
            "Plus de réglages", "AFFICHAGE", "IMAGE", "COMMANDES", "LANCEUR", "Par défaut", "Oui", "Non", "Bas", "Moyen", "Élevé", "Résolution", "Vrai plein écran", "Lissage", "Celui du jeu", "Échelle de rendu", "Reflets", "Eau seulement", "Tous", "Aucun", "Lumière", "Plate", "Dynamique", "Lumière de nuit", "Attente des shaders", "Moins de saccades", "Moins de pop-in", "Priorité", "Normale", "Cœurs rapides", "Plus de threads", "Mode efficacité", "Mémoire des textures", "Manette", "Combinées", "Séparées", "Clavier seulement", "En jeu", "Ne rien faire", "Réduire", "Journal", "Avertissements", "Erreurs seulement", "Vider le cache des shaders", "Supprimer le cache des shaders ? Le prochain lancement les recompilera (quelques minutes).", "Cache des shaders supprimé.", "Réinitialiser", "Clic pour changer, clic droit pour revenir. S'applique à la prochaine partie. Échelle de rendu : Look Xbox et Ray tracing seulement.", "ID d'app Discord personnelle (facultatif)");
        Add("de", "Deutsch",
            "Sprache wählen", "Weiter", "SPIELEN", "STOPP", "Wird gestartet...", "Läuft", "Bereit", "Spielordner", "Durchsuchen...",
            "game_scarlett_master.exe ist nicht in diesem Ordner", "Randloses Vollbild", "FPS-Anzeige (F3 blendet aus)", "In Discord anzeigen",
            "Discord-Anwendungs-ID", "Series-X-Profil (mehr RAM)", "Protokoll öffnen", "Sprache", "Nach Updates suchen",
            "Version {0} ist verfügbar (du hast {1}). Jetzt aktualisieren?", "Du hast die neueste Version.", "Update fehlgeschlagen: {0}",
            "Update wird heruntergeladen...", "Der erste Start kompiliert Shader und kann einige Minuten dauern.", "Das Spiel wurde beendet.",
            "Das Spiel wurde mit einem Fehler beendet. Details im Protokoll.", "Wähle den Ordner mit game_scarlett_master.exe",
            "Keine Spieldateien enthalten. Du brauchst deine eigene Kopie.", "victory.exe wurde neben dem Launcher nicht gefunden.", "OPTIONEN",
            "Schließe das Spiel vor dem Update.", "Aktualisieren", "Später",
            "Das Spiel konnte nicht starten:\n\n{0}", "Dieser Prozessor hat kein AVX2, das Xbox-Series-Spiele brauchen, und kann das Spiel daher nicht ausführen (zum Beispiel Intel Xeon E5 v1/v2, Core 2./3. Generation, AMD FX).",
            "Grafik", "Leistung", "Ausgewogen", "Xbox-Look", "Raytracing", "FPS-Limit", "30 (Spiel)", "Series-S-Profil, flaches Licht. Am schnellsten (~25 fps).", "Series S mit Licht im Xbox-Stil (~23 fps).", "Series X, am nächsten an der Konsole (~20 fps, mehr RAM).", "Raytracing wie auf Series X. Sehr langsam (~10 fps).", "Auf deinem PC: etwa {0} fps (Schätzung).", "Zu wenig RAM für diesen Modus: Ruckler zu erwarten.",
            "Mehr Einstellungen", "ANZEIGE", "BILD", "STEUERUNG", "LAUNCHER", "Standard", "Ein", "Aus", "Niedrig", "Mittel", "Hoch", "Auflösung", "Echtes Vollbild", "Glättung", "Die des Spiels", "Renderskalierung", "Spiegelungen", "Nur Wasser", "Alle", "Keine", "Licht", "Flach", "Dynamisch", "Nachtlicht", "Shader-Wartezeit", "Weniger Ruckler", "Weniger Pop-in", "Priorität", "Normal", "Schnelle Kerne", "Mehr Threads", "Effizienzmodus", "Texturspeicher", "Controller", "Kombiniert", "Getrennt", "Nur Tastatur", "Beim Spielen", "Nichts tun", "Minimieren", "Protokoll", "Nur Warnungen", "Nur Fehler", "Shader-Cache leeren", "Shader-Cache löschen? Beim nächsten Start werden die Shader neu kompiliert (einige Minuten).", "Shader-Cache gelöscht.", "Zurücksetzen", "Klick zum Ändern, Rechtsklick zurück. Gilt ab dem nächsten Spielstart. Renderskalierung: nur Xbox-Look und Raytracing.", "Eigene Discord-App-ID (optional)");
        Add("it", "Italiano",
            "Scegli la lingua", "Continua", "GIOCA", "FERMA", "Avvio...", "In esecuzione", "Pronto", "Cartella del gioco", "Sfoglia...",
            "game_scarlett_master.exe non è in questa cartella", "Schermo intero senza bordi", "Contatore FPS (F3 lo nasconde)", "Mostra su Discord",
            "ID applicazione Discord", "Profilo Series X (più RAM)", "Apri registro", "Lingua", "Cerca aggiornamenti",
            "È disponibile la versione {0} (hai la {1}). Aggiornare ora?", "Hai l'ultima versione.", "Aggiornamento non riuscito: {0}",
            "Download dell'aggiornamento...", "Il primo avvio compila gli shader e può richiedere alcuni minuti.", "Il gioco si è chiuso.",
            "Il gioco si è chiuso con un errore. Apri il registro per i dettagli.", "Seleziona la cartella che contiene game_scarlett_master.exe",
            "Nessun file del gioco incluso. Serve la tua copia.", "victory.exe non trovato accanto al launcher.", "OPZIONI",
            "Chiudi il gioco prima di aggiornare.", "Aggiorna", "Più tardi",
            "Il gioco non è riuscito ad avviarsi:\n\n{0}", "Questo processore non ha AVX2, necessario ai giochi Xbox Series, quindi non può eseguire il gioco (ad esempio Intel Xeon E5 v1/v2, Core di 2ª/3ª generazione, AMD FX).",
            "Grafica", "Prestazioni", "Bilanciato", "Aspetto Xbox", "Ray tracing", "Limite FPS", "30 (gioco)", "Profilo Series S, luce piatta. Il più veloce (~25 fps).", "Series S con la luce in stile Xbox (~23 fps).", "Series X, il più simile alla console (~20 fps, più RAM).", "Ray tracing come su Series X. Molto lento (~10 fps).", "Sul tuo PC: circa {0} fps (stima).", "RAM insufficiente per questa modalità: ci saranno scatti.",
            "Altre impostazioni", "SCHERMO", "IMMAGINE", "CONTROLLI", "LAUNCHER", "Predefinito", "Sì", "No", "Basso", "Medio", "Alto", "Risoluzione", "Schermo intero reale", "Levigatura", "Quella del gioco", "Scala di rendering", "Riflessi", "Solo acqua", "Tutti", "Nessuno", "Luce", "Piatta", "Dinamica", "Luce notturna", "Attesa shader", "Meno scatti", "Meno pop-in", "Priorità", "Normale", "Core veloci", "Più thread", "Modalità efficienza", "Memoria texture", "Controller", "Combinati", "Separati", "Solo tastiera", "Durante il gioco", "Non fare nulla", "Riduci a icona", "Registro", "Solo avvisi", "Solo errori", "Svuota cache shader", "Eliminare la cache degli shader? Al prossimo avvio verranno ricompilati (qualche minuto).", "Cache degli shader eliminata.", "Ripristina", "Clic per cambiare, clic destro per tornare indietro. Vale dalla prossima partita. Scala di rendering: solo Aspetto Xbox e Ray tracing.", "ID app Discord personale (facoltativo)");
        Add("pt", "Português",
            "Escolha o seu idioma", "Continuar", "JOGAR", "PARAR", "A iniciar...", "Em execução", "Pronto", "Pasta do jogo", "Procurar...",
            "game_scarlett_master.exe não está nesta pasta", "Ecrã inteiro sem margens", "Contador de FPS (F3 oculta)", "Mostrar no Discord",
            "ID da aplicação Discord", "Perfil Series X (usa mais RAM)", "Abrir registo", "Idioma", "Procurar atualizações",
            "A versão {0} está disponível (tem a {1}). Atualizar agora?", "Tem a versão mais recente.", "Falha na atualização: {0}",
            "A transferir atualização...", "O primeiro arranque compila shaders e pode demorar alguns minutos.", "O jogo fechou.",
            "O jogo fechou com um erro. Abra o registo para ver detalhes.", "Selecione a pasta que contém game_scarlett_master.exe",
            "Não inclui ficheiros do jogo. Precisa da sua própria cópia.", "victory.exe não foi encontrado junto ao launcher.", "OPÇÕES",
            "Feche o jogo antes de atualizar.", "Atualizar", "Mais tarde",
            "O jogo não conseguiu arrancar:\n\n{0}", "Este processador não tem AVX2, de que os jogos Xbox Series precisam, por isso não consegue executar o jogo (por exemplo Intel Xeon E5 v1/v2, Core de 2.ª/3.ª geração, AMD FX).",
            "Gráficos", "Desempenho", "Equilibrado", "Aspeto Xbox", "Ray tracing", "Limite de FPS", "30 (jogo)", "Perfil Series S, luz plana. O mais rápido (~25 fps).", "Series S com a luz ao estilo Xbox (~23 fps).", "Series X, o mais parecido com a consola (~20 fps, mais RAM).", "Ray tracing como na Series X. Muito lento (~10 fps).", "No teu PC: cerca de {0} fps (estimativa).", "RAM insuficiente para este modo: haverá engasgos.",
            "Mais definições", "ECRÃ", "IMAGEM", "CONTROLOS", "LANÇADOR", "Predefinido", "Sim", "Não", "Baixo", "Médio", "Alto", "Resolução", "Ecrã inteiro real", "Suavização", "A do jogo", "Escala de render", "Reflexos", "Só água", "Todos", "Nenhum", "Luz", "Plana", "Dinâmica", "Luz noturna", "Espera de shaders", "Menos engasgos", "Menos pop-in", "Prioridade", "Normal", "Núcleos rápidos", "Mais threads", "Modo de eficiência", "Memória de texturas", "Comando", "Combinados", "Separados", "Só teclado", "Ao jogar", "Não fazer nada", "Minimizar", "Registo", "Só avisos", "Só erros", "Limpar cache de shaders", "Apagar a cache de shaders? O próximo arranque volta a compilá-los (alguns minutos).", "Cache de shaders apagada.", "Repor", "Clique para mudar, clique direito para voltar. Aplica-se na próxima vez que jogar. Escala de render: só Aspeto Xbox e Ray tracing.", "ID de app Discord própria (opcional)");
        Add("pt-BR", "Português (Brasil)",
            "Escolha seu idioma", "Continuar", "JOGAR", "PARAR", "Iniciando...", "Em execução", "Pronto", "Pasta do jogo", "Procurar...",
            "game_scarlett_master.exe não está nesta pasta", "Tela cheia sem bordas", "Contador de FPS (F3 oculta)", "Mostrar no Discord",
            "ID do aplicativo Discord", "Perfil Series X (usa mais RAM)", "Abrir log", "Idioma", "Verificar atualizações",
            "A versão {0} está disponível (você tem a {1}). Atualizar agora?", "Você tem a versão mais recente.", "Falha na atualização: {0}",
            "Baixando atualização...", "A primeira inicialização compila shaders e pode levar alguns minutos.", "O jogo foi fechado.",
            "O jogo fechou com um erro. Abra o log para ver detalhes.", "Selecione a pasta que contém game_scarlett_master.exe",
            "Nenhum arquivo do jogo incluído. Você precisa da sua própria cópia.", "victory.exe não foi encontrado ao lado do launcher.", "OPÇÕES",
            "Feche o jogo antes de atualizar.", "Atualizar", "Mais tarde",
            "O jogo não conseguiu iniciar:\n\n{0}", "Este processador não tem AVX2, que os jogos de Xbox Series precisam, então não consegue rodar o jogo (por exemplo Intel Xeon E5 v1/v2, Core de 2ª/3ª geração, AMD FX).",
            "Gráficos", "Desempenho", "Equilibrado", "Visual Xbox", "Ray tracing", "Limite de FPS", "30 (jogo)", "Perfil Series S, luz chapada. O mais rápido (~25 fps).", "Series S com a luz no estilo Xbox (~23 fps).", "Series X, o mais parecido com o console (~20 fps, mais RAM).", "Ray tracing como no Series X. Muito lento (~10 fps).", "No seu PC: cerca de {0} fps (estimativa).", "RAM insuficiente para este modo: vai engasgar.",
            "Mais configurações", "TELA", "IMAGEM", "CONTROLES", "INICIADOR", "Padrão", "Sim", "Não", "Baixo", "Médio", "Alto", "Resolução", "Tela cheia real", "Suavização", "A do jogo", "Escala de renderização", "Reflexos", "Só água", "Todos", "Nenhum", "Luz", "Chapada", "Dinâmica", "Luz noturna", "Espera de shaders", "Menos travadas", "Menos pop-in", "Prioridade", "Normal", "Núcleos rápidos", "Mais threads", "Modo de eficiência", "Memória de texturas", "Controle", "Combinados", "Separados", "Só teclado", "Ao jogar", "Não fazer nada", "Minimizar", "Registro", "Só avisos", "Só erros", "Limpar cache de shaders", "Apagar o cache de shaders? A próxima inicialização vai compilá-los de novo (alguns minutos).", "Cache de shaders apagado.", "Redefinir", "Clique para mudar, clique direito para voltar. Vale na próxima vez que você jogar. Escala de renderização: só Visual Xbox e Ray tracing.", "ID de app do Discord próprio (opcional)");
        Add("ru", "Русский",
            "Выберите язык", "Продолжить", "ИГРАТЬ", "СТОП", "Запуск...", "Запущено", "Готово", "Папка игры", "Обзор...",
            "В этой папке нет game_scarlett_master.exe", "Полноэкранный режим без рамки", "Счётчик FPS (F3 скрывает)", "Показывать в Discord",
            "ID приложения Discord", "Профиль Series X (больше ОЗУ)", "Открыть журнал", "Язык", "Проверить обновления",
            "Доступна версия {0} (у вас {1}). Обновить сейчас?", "У вас последняя версия.", "Ошибка обновления: {0}",
            "Загрузка обновления...", "Первый запуск компилирует шейдеры и может занять несколько минут.", "Игра закрыта.",
            "Игра закрылась с ошибкой. Подробности в журнале.", "Выберите папку с game_scarlett_master.exe",
            "Файлы игры не включены. Нужна ваша собственная копия.", "victory.exe не найден рядом с лаунчером.", "НАСТРОЙКИ",
            "Закройте игру перед обновлением.", "Обновить", "Позже",
            "Не удалось запустить игру:\n\n{0}", "Этот процессор не поддерживает AVX2, необходимый играм Xbox Series, поэтому игра на нём не запустится (например, Intel Xeon E5 v1/v2, Core 2-го/3-го поколения, AMD FX).",
            "Графика", "Производительность", "Баланс", "Как на Xbox", "Трассировка лучей", "Лимит FPS", "30 (игра)", "Профиль Series S, плоский свет. Самый быстрый (~25 fps).", "Series S со светом как на Xbox (~23 fps).", "Series X, ближе всего к консоли (~20 fps, больше ОЗУ).", "Трассировка лучей как на Series X. Очень медленно (~10 fps).", "На вашем ПК: около {0} fps (оценка).", "Мало ОЗУ для этого режима: будут подтормаживания.",
            "Больше настроек", "ЭКРАН", "ИЗОБРАЖЕНИЕ", "УПРАВЛЕНИЕ", "ЛАУНЧЕР", "По умолчанию", "Вкл", "Выкл", "Низко", "Средне", "Высоко", "Разрешение", "Настоящий полный экран", "Сглаживание", "Игровое", "Масштаб рендера", "Отражения", "Только вода", "Все", "Нет", "Свет", "Ровный", "Динамический", "Ночной свет", "Ожидание шейдеров", "Меньше фризов", "Меньше подгрузки", "Приоритет", "Обычный", "Быстрые ядра", "Больше потоков", "Режим эффективности", "Память текстур", "Геймпад", "Общий", "Раздельно", "Только клавиатура", "Во время игры", "Ничего", "Свернуть", "Журнал", "Только предупреждения", "Только ошибки", "Очистить кэш шейдеров", "Удалить кэш шейдеров? При следующем запуске они снова скомпилируются (несколько минут).", "Кэш шейдеров удалён.", "Сбросить", "Клик — изменить, правый клик — назад. Применится при следующем запуске. Масштаб рендера: только «Как на Xbox» и трассировка лучей.", "Свой ID приложения Discord (необязательно)");
        Add("uk", "Українська",
            "Оберіть мову", "Продовжити", "ГРАТИ", "СТОП", "Запуск...", "Запущено", "Готово", "Тека гри", "Огляд...",
            "У цій теці немає game_scarlett_master.exe", "Повноекранний режим без рамки", "Лічильник FPS (F3 приховує)", "Показувати в Discord",
            "ID застосунку Discord", "Профіль Series X (більше ОЗП)", "Відкрити журнал", "Мова", "Перевірити оновлення",
            "Доступна версія {0} (у вас {1}). Оновити зараз?", "У вас остання версія.", "Помилка оновлення: {0}",
            "Завантаження оновлення...", "Перший запуск компілює шейдери й може тривати кілька хвилин.", "Гру закрито.",
            "Гра закрилася з помилкою. Подробиці в журналі.", "Оберіть теку з game_scarlett_master.exe",
            "Файли гри не включено. Потрібна ваша власна копія.", "victory.exe не знайдено поруч із лаунчером.", "НАЛАШТУВАННЯ",
            "Закрийте гру перед оновленням.", "Оновити", "Пізніше",
            "Не вдалося запустити гру:\n\n{0}", "Цей процесор не підтримує AVX2, потрібний іграм Xbox Series, тому гра на ньому не запуститься (наприклад, Intel Xeon E5 v1/v2, Core 2-го/3-го покоління, AMD FX).",
            "Графіка", "Продуктивність", "Баланс", "Як на Xbox", "Трасування променів", "Ліміт FPS", "30 (гра)", "Профіль Series S, пласке світло. Найшвидший (~25 fps).", "Series S зі світлом як на Xbox (~23 fps).", "Series X, найближче до консолі (~20 fps, більше ОЗП).", "Трасування променів як на Series X. Дуже повільно (~10 fps).", "На вашому ПК: близько {0} fps (оцінка).", "Замало ОЗП для цього режиму: будуть підвисання.",
            "Більше налаштувань", "ЕКРАН", "ЗОБРАЖЕННЯ", "КЕРУВАННЯ", "ЛАУНЧЕР", "За замовчуванням", "Увімк", "Вимк", "Низько", "Середньо", "Високо", "Роздільність", "Справжній повний екран", "Згладжування", "Ігрове", "Масштаб рендера", "Відбиття", "Лише вода", "Усі", "Жодних", "Світло", "Рівне", "Динамічне", "Нічне світло", "Очікування шейдерів", "Менше фризів", "Менше підвантаження", "Пріоритет", "Звичайний", "Швидкі ядра", "Більше потоків", "Режим ефективності", "Пам'ять текстур", "Геймпад", "Спільний", "Окремо", "Лише клавіатура", "Під час гри", "Нічого", "Згорнути", "Журнал", "Лише попередження", "Лише помилки", "Очистити кеш шейдерів", "Видалити кеш шейдерів? Під час наступного запуску вони знову скомпілюються (кілька хвилин).", "Кеш шейдерів видалено.", "Скинути", "Клік — змінити, правий клік — назад. Застосується під час наступного запуску. Масштаб рендера: лише «Як на Xbox» і трасування променів.", "Свій ID застосунку Discord (необов'язково)");
        Add("pl", "Polski",
            "Wybierz język", "Dalej", "GRAJ", "STOP", "Uruchamianie...", "Uruchomiona", "Gotowe", "Folder gry", "Przeglądaj...",
            "W tym folderze nie ma game_scarlett_master.exe", "Pełny ekran bez ramek", "Licznik FPS (F3 ukrywa)", "Pokaż w Discordzie",
            "ID aplikacji Discord", "Profil Series X (więcej RAM)", "Otwórz dziennik", "Język", "Sprawdź aktualizacje",
            "Dostępna jest wersja {0} (masz {1}). Zaktualizować teraz?", "Masz najnowszą wersję.", "Aktualizacja nie powiodła się: {0}",
            "Pobieranie aktualizacji...", "Pierwsze uruchomienie kompiluje shadery i może potrwać kilka minut.", "Gra została zamknięta.",
            "Gra zamknęła się z błędem. Szczegóły w dzienniku.", "Wybierz folder zawierający game_scarlett_master.exe",
            "Brak plików gry. Potrzebujesz własnej kopii.", "Nie znaleziono victory.exe obok launchera.", "OPCJE",
            "Zamknij grę przed aktualizacją.", "Aktualizuj", "Później",
            "Nie udało się uruchomić gry:\n\n{0}", "Ten procesor nie obsługuje AVX2, którego wymagają gry Xbox Series, więc nie uruchomi gry (na przykład Intel Xeon E5 v1/v2, Core 2./3. generacji, AMD FX).",
            "Grafika", "Wydajność", "Zrównoważony", "Wygląd Xbox", "Ray tracing", "Limit FPS", "30 (gra)", "Profil Series S, płaskie światło. Najszybszy (~25 fps).", "Series S ze światłem w stylu Xbox (~23 fps).", "Series X, najbliżej konsoli (~20 fps, więcej RAM).", "Ray tracing jak na Series X. Bardzo wolno (~10 fps).", "Na twoim PC: około {0} fps (szacunkowo).", "Za mało RAM dla tego trybu: będą przycięcia.",
            "Więcej ustawień", "EKRAN", "OBRAZ", "STEROWANIE", "LAUNCHER", "Domyślnie", "Wł.", "Wył.", "Niski", "Średni", "Wysoki", "Rozdzielczość", "Prawdziwy pełny ekran", "Wygładzanie", "Gry", "Skala renderowania", "Odbicia", "Tylko woda", "Wszystkie", "Brak", "Światło", "Płaskie", "Dynamiczne", "Światło nocne", "Czekanie na shadery", "Mniej przycięć", "Mniej doczytywania", "Priorytet", "Normalny", "Szybkie rdzenie", "Więcej wątków", "Tryb wydajności", "Pamięć tekstur", "Kontroler", "Połączone", "Osobno", "Tylko klawiatura", "Podczas gry", "Nic nie rób", "Minimalizuj", "Dziennik", "Tylko ostrzeżenia", "Tylko błędy", "Wyczyść pamięć shaderów", "Usunąć pamięć podręczną shaderów? Przy następnym uruchomieniu zostaną skompilowane ponownie (kilka minut).", "Pamięć shaderów usunięta.", "Przywróć", "Kliknij, by zmienić, prawy przycisk, by cofnąć. Działa od następnej gry. Skala renderowania: tylko Wygląd Xbox i Ray tracing.", "Własne ID aplikacji Discord (opcjonalnie)");
        Add("nl", "Nederlands",
            "Kies je taal", "Doorgaan", "SPELEN", "STOPPEN", "Starten...", "Actief", "Klaar", "Spelmap", "Bladeren...",
            "game_scarlett_master.exe staat niet in deze map", "Randloos volledig scherm", "FPS-teller (F3 verbergt)", "Tonen in Discord",
            "Discord-applicatie-ID", "Series X-profiel (meer RAM)", "Logboek openen", "Taal", "Zoeken naar updates",
            "Versie {0} is beschikbaar (je hebt {1}). Nu bijwerken?", "Je hebt de nieuwste versie.", "Bijwerken mislukt: {0}",
            "Update downloaden...", "De eerste start compileert shaders en kan enkele minuten duren.", "Het spel is gesloten.",
            "Het spel is gesloten met een fout. Open het logboek voor details.", "Selecteer de map met game_scarlett_master.exe",
            "Geen spelbestanden inbegrepen. Je hebt je eigen kopie nodig.", "victory.exe niet gevonden naast de launcher.", "OPTIES",
            "Sluit het spel voordat je bijwerkt.", "Bijwerken", "Later",
            "Het spel kon niet starten:\n\n{0}", "Deze processor heeft geen AVX2, dat Xbox Series-games nodig hebben, en kan het spel dus niet draaien (bijvoorbeeld Intel Xeon E5 v1/v2, Core 2e/3e generatie, AMD FX).",
            "Graphics", "Prestaties", "Gebalanceerd", "Xbox-look", "Raytracing", "FPS-limiet", "30 (spel)", "Series S-profiel, vlak licht. Het snelst (~25 fps).", "Series S met licht in Xbox-stijl (~23 fps).", "Series X, het dichtst bij de console (~20 fps, meer RAM).", "Raytracing zoals op Series X. Erg traag (~10 fps).", "Op jouw pc: ongeveer {0} fps (schatting).", "Te weinig RAM voor deze modus: reken op haperingen.",
            "Meer instellingen", "SCHERM", "BEELD", "BESTURING", "LAUNCHER", "Standaard", "Aan", "Uit", "Laag", "Middel", "Hoog", "Resolutie", "Echt volledig scherm", "Gladmaken", "Die van de game", "Renderschaal", "Reflecties", "Alleen water", "Alle", "Geen", "Licht", "Vlak", "Dynamisch", "Nachtlicht", "Wachten op shaders", "Minder haperingen", "Minder pop-in", "Prioriteit", "Normaal", "Snelle kernen", "Meer threads", "Efficiëntiemodus", "Textuurgeheugen", "Controller", "Gecombineerd", "Apart", "Alleen toetsenbord", "Tijdens spelen", "Niets doen", "Minimaliseren", "Logboek", "Alleen waarschuwingen", "Alleen fouten", "Shadercache wissen", "Shadercache verwijderen? De volgende start compileert de shaders opnieuw (enkele minuten).", "Shadercache verwijderd.", "Herstellen", "Klik om te wijzigen, rechtsklik om terug te gaan. Geldt vanaf de volgende keer spelen. Renderschaal: alleen Xbox-look en raytracing.", "Eigen Discord-app-ID (optioneel)");
        Add("tr", "Türkçe",
            "Dilinizi seçin", "Devam", "OYNA", "DURDUR", "Başlatılıyor...", "Çalışıyor", "Hazır", "Oyun klasörü", "Gözat...",
            "game_scarlett_master.exe bu klasörde değil", "Kenarlıksız tam ekran", "FPS sayacı (F3 gizler)", "Discord'da göster",
            "Discord Uygulama Kimliği", "Series X profili (daha fazla RAM)", "Günlüğü aç", "Dil", "Güncellemeleri denetle",
            "{0} sürümü mevcut (sizdeki {1}). Şimdi güncellensin mi?", "En son sürüme sahipsiniz.", "Güncelleme başarısız: {0}",
            "Güncelleme indiriliyor...", "İlk başlatma gölgelendiricileri derler ve birkaç dakika sürebilir.", "Oyun kapandı.",
            "Oyun bir hatayla kapandı. Ayrıntılar için günlüğü açın.", "game_scarlett_master.exe dosyasını içeren klasörü seçin",
            "Oyun dosyaları dahil değildir. Kendi kopyanız gerekir.", "victory.exe başlatıcının yanında bulunamadı.", "SEÇENEKLER",
            "Güncellemeden önce oyunu kapatın.", "Güncelle", "Sonra",
            "Oyun başlatılamadı:\n\n{0}", "Bu işlemcide Xbox Series oyunlarının ihtiyaç duyduğu AVX2 yok, bu yüzden oyunu çalıştıramaz (örneğin Intel Xeon E5 v1/v2, 2./3. nesil Core, AMD FX).",
            "Grafik", "Performans", "Dengeli", "Xbox görünümü", "Işın izleme", "FPS sınırı", "30 (oyun)", "Series S profili, düz ışık. En hızlısı (~25 fps).", "Xbox tarzı ışıkla Series S (~23 fps).", "Series X, konsola en yakın (~20 fps, daha fazla RAM).", "Series X'teki gibi ışın izleme. Çok yavaş (~10 fps).", "Bilgisayarında: yaklaşık {0} fps (tahmini).", "Bu mod için RAM yetersiz: takılmalar olacak.",
            "Daha fazla ayar", "EKRAN", "GÖRÜNTÜ", "KONTROLLER", "BAŞLATICI", "Varsayılan", "Açık", "Kapalı", "Düşük", "Orta", "Yüksek", "Çözünürlük", "Gerçek tam ekran", "Yumuşatma", "Oyununki", "İşleme ölçeği", "Yansımalar", "Sadece su", "Hepsi", "Hiçbiri", "Işık", "Düz", "Dinamik", "Gece ışığı", "Shader bekleme", "Daha az takılma", "Daha az pop-in", "Öncelik", "Normal", "Hızlı çekirdekler", "Daha çok iş parçacığı", "Verimlilik modu", "Doku belleği", "Kumanda", "Birleşik", "Ayrı", "Sadece klavye", "Oynarken", "Hiçbir şey yapma", "Simge durumuna küçült", "Günlük", "Sadece uyarılar", "Sadece hatalar", "Shader önbelleğini temizle", "Shader önbelleği silinsin mi? Bir sonraki açılışta yeniden derlenir (birkaç dakika).", "Shader önbelleği silindi.", "Sıfırla", "Değiştirmek için tıkla, geri gitmek için sağ tıkla. Bir sonraki oyunda geçerli olur. İşleme ölçeği: sadece Xbox görünümü ve Işın izleme.", "Kendi Discord uygulama kimliğin (isteğe bağlı)");
        Add("ar", "العربية",
            "اختر لغتك", "متابعة", "العب", "إيقاف", "جارٍ البدء...", "قيد التشغيل", "جاهز", "مجلد اللعبة", "استعراض...",
            "الملف game_scarlett_master.exe غير موجود في هذا المجلد", "ملء الشاشة بلا حواف", "عداد الإطارات (F3 لإخفائه)", "الإظهار في Discord",
            "معرّف تطبيق Discord", "ملف Series X (ذاكرة أكثر)", "فتح السجل", "اللغة", "التحقق من التحديثات",
            "الإصدار {0} متاح (لديك {1}). هل تريد التحديث الآن؟", "لديك أحدث إصدار.", "فشل التحديث: {0}",
            "جارٍ تنزيل التحديث...", "التشغيل الأول يُترجم المظللات وقد يستغرق بضع دقائق.", "أُغلقت اللعبة.",
            "أُغلقت اللعبة بسبب خطأ. افتح السجل للتفاصيل.", "اختر المجلد الذي يحتوي على game_scarlett_master.exe",
            "لا يتضمن ملفات اللعبة. تحتاج إلى نسختك الخاصة.", "لم يُعثر على victory.exe بجانب المشغّل.", "الخيارات",
            "أغلق اللعبة قبل التحديث.", "تحديث", "لاحقًا",
            "تعذّر تشغيل اللعبة:\n\n{0}", "هذا المعالج لا يدعم AVX2 الذي تحتاجه ألعاب Xbox Series، لذا لا يمكنه تشغيل اللعبة (مثل Intel Xeon E5 v1/v2 وCore من الجيل الثاني/الثالث وAMD FX).",
            "الرسوميات", "الأداء", "متوازن", "مظهر Xbox", "تتبع الأشعة", "حد الإطارات", "30 (اللعبة)", "ملف Series S، إضاءة مسطحة. الأسرع (~25 إطارًا).", "Series S مع إضاءة بأسلوب Xbox (~23 إطارًا).", "Series X، الأقرب إلى الجهاز (~20 إطارًا، ذاكرة أكثر).", "تتبع الأشعة كما في Series X. بطيء جدًا (~10 إطارات).", "على جهازك: حوالي {0} إطار/ث (تقدير).", "الذاكرة غير كافية لهذا الوضع: توقّع تقطّعًا.",
            "إعدادات إضافية", "الشاشة", "الصورة", "التحكم", "المشغّل", "افتراضي", "تشغيل", "إيقاف", "منخفض", "متوسط", "عالٍ", "الدقة", "ملء شاشة حقيقي", "التنعيم", "الخاص باللعبة", "مقياس العرض", "الانعكاسات", "الماء فقط", "الكل", "لا شيء", "الإضاءة", "مسطّحة", "ديناميكية", "إضاءة الليل", "انتظار الشيدرات", "تقطّع أقل", "ظهور متأخر أقل", "الأولوية", "عادية", "الأنوية السريعة", "خيوط أكثر", "وضع الكفاءة", "ذاكرة الخامات", "وحدة التحكم", "مدمجة", "منفصلة", "لوحة المفاتيح فقط", "عند اللعب", "لا تفعل شيئًا", "تصغير", "السجل", "التحذيرات فقط", "الأخطاء فقط", "مسح ذاكرة الشيدرات", "حذف ذاكرة الشيدرات المؤقتة؟ سيُعاد تجميعها في التشغيل التالي (بضع دقائق).", "تم حذف ذاكرة الشيدرات.", "إعادة الضبط", "انقر للتغيير، وانقر بالزر الأيمن للرجوع. يُطبَّق في المرة القادمة التي تلعب فيها. مقياس العرض: لمظهر Xbox وتتبّع الأشعة فقط.", "معرّف تطبيق Discord خاص (اختياري)");
        Add("zh-CN", "简体中文",
            "选择语言", "继续", "开始游戏", "停止", "正在启动...", "运行中", "就绪", "游戏文件夹", "浏览...",
            "此文件夹中没有 game_scarlett_master.exe", "无边框全屏", "FPS 计数器（F3 隐藏）", "在 Discord 中显示",
            "Discord 应用 ID", "Series X 配置（占用更多内存）", "打开日志", "语言", "检查更新",
            "有新版本 {0}（当前 {1}）。现在更新吗？", "已是最新版本。", "更新失败：{0}",
            "正在下载更新...", "首次启动需要编译着色器，可能需要几分钟。", "游戏已关闭。",
            "游戏因错误关闭。请打开日志查看详情。", "选择包含 game_scarlett_master.exe 的文件夹",
            "不包含游戏文件。你需要自己的游戏副本。", "在启动器旁未找到 victory.exe。", "选项",
            "更新前请先关闭游戏。", "更新", "稍后",
            "游戏无法启动：\n\n{0}", "此处理器不支持 Xbox Series 游戏所需的 AVX2，因此无法运行游戏（例如 Intel Xeon E5 v1/v2、第二/三代 Core、AMD FX）。",
            "画面", "性能", "均衡", "Xbox 画质", "光线追踪", "帧率上限", "30（游戏）", "Series S 配置，平面光照。最快（约 25 fps）。", "Series S 加 Xbox 风格光照（约 23 fps）。", "Series X，最接近主机（约 20 fps，更占内存）。", "与 Series X 相同的光线追踪。非常慢（约 10 fps）。", "在你的电脑上：约 {0} fps（估计）。", "此模式内存不足：会出现卡顿。",
            "更多设置", "显示", "画面", "控制", "启动器", "默认", "开", "关", "低", "中", "高", "输出分辨率", "真全屏", "抗锯齿", "游戏自带", "渲染比例", "反射", "仅水面", "全部", "无", "光照", "平面", "动态", "夜间光照", "着色器等待", "更少卡顿", "更少物体延迟出现", "优先级", "普通", "性能核心", "更多线程", "能效模式", "纹理内存", "手柄", "合并", "分开", "仅键盘", "游戏时", "不做任何事", "最小化", "日志", "仅警告", "仅错误", "清除着色器缓存", "删除着色器缓存？下次启动会重新编译（几分钟）。", "着色器缓存已删除。", "重置", "单击切换，右键返回。下次游戏时生效。渲染比例：仅适用于 Xbox 外观和光线追踪。", "自己的 Discord 应用 ID（可选）");
        Add("zh-TW", "繁體中文",
            "選擇語言", "繼續", "開始遊戲", "停止", "正在啟動...", "執行中", "就緒", "遊戲資料夾", "瀏覽...",
            "此資料夾中沒有 game_scarlett_master.exe", "無邊框全螢幕", "FPS 計數器（F3 隱藏）", "在 Discord 中顯示",
            "Discord 應用程式 ID", "Series X 設定檔（使用更多記憶體）", "開啟記錄", "語言", "檢查更新",
            "有新版本 {0}（目前 {1}）。立即更新嗎？", "已是最新版本。", "更新失敗：{0}",
            "正在下載更新...", "首次啟動需要編譯著色器，可能需要幾分鐘。", "遊戲已關閉。",
            "遊戲因錯誤關閉。請開啟記錄查看詳情。", "選擇包含 game_scarlett_master.exe 的資料夾",
            "不包含遊戲檔案。你需要自己的遊戲副本。", "在啟動器旁找不到 victory.exe。", "選項",
            "更新前請先關閉遊戲。", "更新", "稍後",
            "遊戲無法啟動：\n\n{0}", "此處理器不支援 Xbox Series 遊戲所需的 AVX2，因此無法執行遊戲（例如 Intel Xeon E5 v1/v2、第二/三代 Core、AMD FX）。",
            "畫面", "效能", "均衡", "Xbox 畫質", "光線追蹤", "幀率上限", "30（遊戲）", "Series S 設定，平面光照。最快（約 25 fps）。", "Series S 加 Xbox 風格光照（約 23 fps）。", "Series X，最接近主機（約 20 fps，更佔記憶體）。", "與 Series X 相同的光線追蹤。非常慢（約 10 fps）。", "在你的電腦上：約 {0} fps（估計）。", "此模式記憶體不足：會出現卡頓。",
            "更多設定", "顯示", "畫面", "控制", "啟動器", "預設", "開", "關", "低", "中", "高", "輸出解析度", "真全螢幕", "抗鋸齒", "遊戲內建", "渲染比例", "反射", "僅水面", "全部", "無", "光照", "平面", "動態", "夜間光照", "著色器等待", "更少卡頓", "更少物件延遲出現", "優先順序", "一般", "效能核心", "更多執行緒", "效率模式", "材質記憶體", "手把", "合併", "分開", "僅鍵盤", "遊戲時", "不做任何事", "最小化", "記錄", "僅警告", "僅錯誤", "清除著色器快取", "刪除著色器快取？下次啟動會重新編譯（幾分鐘）。", "著色器快取已刪除。", "重設", "按一下切換，按右鍵返回。下次遊戲時生效。渲染比例：僅適用於 Xbox 外觀與光線追蹤。", "自己的 Discord 應用程式 ID（選填）");
        Add("ja", "日本語",
            "言語を選択", "続行", "プレイ", "停止", "起動中...", "実行中", "準備完了", "ゲームフォルダー", "参照...",
            "このフォルダーに game_scarlett_master.exe がありません", "ボーダーレス全画面", "FPS カウンター（F3 で非表示）", "Discord に表示",
            "Discord アプリケーション ID", "Series X プロファイル（RAM 使用量増）", "ログを開く", "言語", "アップデートを確認",
            "バージョン {0} が利用可能です（現在 {1}）。今すぐ更新しますか？", "最新バージョンです。", "更新に失敗しました: {0}",
            "アップデートをダウンロード中...", "初回起動時はシェーダーをコンパイルするため数分かかることがあります。", "ゲームが終了しました。",
            "ゲームがエラーで終了しました。詳細はログを確認してください。", "game_scarlett_master.exe があるフォルダーを選択してください",
            "ゲームファイルは含まれていません。ご自身のコピーが必要です。", "ランチャーの横に victory.exe が見つかりません。", "オプション",
            "更新する前にゲームを終了してください。", "更新", "後で",
            "ゲームを起動できませんでした：\n\n{0}", "このプロセッサーは Xbox Series のゲームに必要な AVX2 に対応していないため、ゲームを実行できません（例：Intel Xeon E5 v1/v2、第2/第3世代 Core、AMD FX）。",
            "グラフィック", "パフォーマンス", "バランス", "Xbox 風", "レイトレーシング", "FPS 上限", "30（ゲーム）", "Series S プロファイル、平坦な光。最速（約 25 fps）。", "Series S に Xbox 風の光（約 23 fps）。", "Series X、本体に最も近い（約 20 fps、RAM 多め）。", "Series X と同じレイトレーシング。とても重い（約 10 fps）。", "あなたのPCでは：約 {0} fps（推定）。", "このモードにはRAMが足りません：カクつきが出ます。",
            "その他の設定", "画面", "画質", "操作", "ランチャー", "デフォルト", "オン", "オフ", "低", "中", "高", "出力解像度", "本当のフルスクリーン", "アンチエイリアス", "ゲーム標準", "描画スケール", "反射", "水面のみ", "すべて", "なし", "ライト", "フラット", "ダイナミック", "夜の明るさ", "シェーダー待ち", "カクつきを減らす", "表示遅れを減らす", "優先度", "通常", "高速コア", "スレッドを増やす", "効率モード", "テクスチャメモリ", "コントローラー", "まとめる", "別々", "キーボードのみ", "プレイ中", "何もしない", "最小化", "ログ", "警告のみ", "エラーのみ", "シェーダーキャッシュを削除", "シェーダーキャッシュを削除しますか？次回起動時に再コンパイルされます（数分）。", "シェーダーキャッシュを削除しました。", "リセット", "クリックで変更、右クリックで戻る。次回プレイ時に反映されます。描画スケールは Xbox 風とレイトレーシングのみ。", "自分の Discord アプリ ID（任意）");
        Add("ko", "한국어",
            "언어 선택", "계속", "플레이", "중지", "시작 중...", "실행 중", "준비됨", "게임 폴더", "찾아보기...",
            "이 폴더에 game_scarlett_master.exe가 없습니다", "테두리 없는 전체 화면", "FPS 카운터 (F3으로 숨김)", "Discord에 표시",
            "Discord 애플리케이션 ID", "Series X 프로필 (RAM 더 사용)", "로그 열기", "언어", "업데이트 확인",
            "버전 {0}을(를) 사용할 수 있습니다 (현재 {1}). 지금 업데이트할까요?", "최신 버전입니다.", "업데이트 실패: {0}",
            "업데이트 다운로드 중...", "첫 실행 시 셰이더를 컴파일하므로 몇 분 걸릴 수 있습니다.", "게임이 종료되었습니다.",
            "게임이 오류로 종료되었습니다. 자세한 내용은 로그를 확인하세요.", "game_scarlett_master.exe가 있는 폴더를 선택하세요",
            "게임 파일은 포함되어 있지 않습니다. 본인 소유의 사본이 필요합니다.", "런처 옆에서 victory.exe를 찾을 수 없습니다.", "옵션",
            "업데이트하기 전에 게임을 종료하세요.", "업데이트", "나중에",
            "게임을 시작할 수 없습니다:\n\n{0}", "이 프로세서는 Xbox Series 게임에 필요한 AVX2를 지원하지 않아 게임을 실행할 수 없습니다(예: Intel Xeon E5 v1/v2, 2/3세대 Core, AMD FX).",
            "그래픽", "성능", "균형", "Xbox 느낌", "레이 트레이싱", "FPS 제한", "30 (게임)", "Series S 프로필, 평면 조명. 가장 빠름 (~25 fps).", "Xbox 스타일 조명의 Series S (~23 fps).", "Series X, 콘솔과 가장 비슷함 (~20 fps, RAM 더 사용).", "Series X와 같은 레이 트레이싱. 매우 느림 (~10 fps).", "내 PC에서: 약 {0} fps (추정).", "이 모드에는 RAM이 부족합니다: 끊김이 있을 수 있습니다.",
            "추가 설정", "디스플레이", "화면", "조작", "런처", "기본값", "켜기", "끄기", "낮음", "보통", "높음", "출력 해상도", "진짜 전체 화면", "안티앨리어싱", "게임 기본", "렌더 배율", "반사", "물만", "모두", "없음", "조명", "평면", "동적", "야간 조명", "셰이더 대기", "끊김 줄이기", "팝인 줄이기", "우선순위", "보통", "고성능 코어", "스레드 늘리기", "효율 모드", "텍스처 메모리", "컨트롤러", "합치기", "따로", "키보드만", "플레이 중", "아무것도 안 함", "최소화", "로그", "경고만", "오류만", "셰이더 캐시 지우기", "셰이더 캐시를 삭제할까요? 다음 실행 때 다시 컴파일합니다(몇 분).", "셰이더 캐시를 삭제했습니다.", "초기화", "클릭하면 변경, 오른쪽 클릭하면 이전으로. 다음 플레이부터 적용됩니다. 렌더 배율: Xbox 룩과 레이 트레이싱 전용.", "내 Discord 앱 ID (선택)");
        Add("hi", "हिन्दी",
            "अपनी भाषा चुनें", "जारी रखें", "खेलें", "रोकें", "शुरू हो रहा है...", "चल रहा है", "तैयार", "गेम फ़ोल्डर", "ब्राउज़ करें...",
            "इस फ़ोल्डर में game_scarlett_master.exe नहीं है", "बॉर्डरलेस फ़ुलस्क्रीन", "FPS काउंटर (F3 से छिपाएँ)", "Discord में दिखाएँ",
            "Discord ऐप्लिकेशन ID", "Series X प्रोफ़ाइल (अधिक RAM)", "लॉग खोलें", "भाषा", "अपडेट जाँचें",
            "संस्करण {0} उपलब्ध है (आपके पास {1} है)। अभी अपडेट करें?", "आपके पास नवीनतम संस्करण है।", "अपडेट विफल: {0}",
            "अपडेट डाउनलोड हो रहा है...", "पहली बार शुरू करने पर शेडर कंपाइल होते हैं और कुछ मिनट लग सकते हैं।", "गेम बंद हो गया।",
            "गेम एक त्रुटि के साथ बंद हुआ। विवरण के लिए लॉग खोलें।", "game_scarlett_master.exe वाला फ़ोल्डर चुनें",
            "गेम फ़ाइलें शामिल नहीं हैं। आपको अपनी कॉपी चाहिए।", "लॉन्चर के पास victory.exe नहीं मिला।", "विकल्प",
            "अपडेट करने से पहले गेम बंद करें।", "अपडेट करें", "बाद में",
            "गेम शुरू नहीं हो सका:\n\n{0}", "इस प्रोसेसर में AVX2 नहीं है, जिसकी Xbox Series गेम्स को ज़रूरत होती है, इसलिए यह गेम नहीं चला सकता (जैसे Intel Xeon E5 v1/v2, दूसरी/तीसरी पीढ़ी के Core, AMD FX)।",
            "ग्राफ़िक्स", "परफ़ॉर्मेंस", "संतुलित", "Xbox जैसा", "रे ट्रेसिंग", "FPS सीमा", "30 (गेम)", "Series S प्रोफ़ाइल, सपाट रोशनी। सबसे तेज़ (~25 fps)।", "Xbox जैसी रोशनी के साथ Series S (~23 fps)।", "Series X, कंसोल के सबसे करीब (~20 fps, ज़्यादा RAM)।", "Series X जैसा रे ट्रेसिंग। बहुत धीमा (~10 fps)।", "आपके पीसी पर: लगभग {0} fps (अनुमान)।", "इस मोड के लिए RAM कम है: रुकावटें आएँगी।",
            "और सेटिंग्स", "डिस्प्ले", "तस्वीर", "कंट्रोल", "लॉन्चर", "डिफ़ॉल्ट", "चालू", "बंद", "कम", "मध्यम", "ज़्यादा", "रिज़ॉल्यूशन", "असली फ़ुलस्क्रीन", "स्मूदिंग", "गेम का अपना", "रेंडर स्केल", "प्रतिबिंब", "सिर्फ़ पानी", "सभी", "कोई नहीं", "रोशनी", "सपाट", "डायनामिक", "रात की रोशनी", "शेडर प्रतीक्षा", "कम रुकावट", "कम पॉप-इन", "प्राथमिकता", "सामान्य", "तेज़ कोर", "ज़्यादा थ्रेड", "दक्षता मोड", "टेक्सचर मेमोरी", "कंट्रोलर", "मिले हुए", "अलग-अलग", "सिर्फ़ कीबोर्ड", "खेलते समय", "कुछ न करें", "छोटा करें", "लॉग", "सिर्फ़ चेतावनियाँ", "सिर्फ़ त्रुटियाँ", "शेडर कैश साफ़ करें", "शेडर कैश हटाएँ? अगली बार शुरू होने पर शेडर फिर से कंपाइल होंगे (कुछ मिनट)।", "शेडर कैश हटा दिया गया।", "रीसेट", "बदलने के लिए क्लिक करें, वापस जाने के लिए राइट क्लिक। अगली बार खेलने पर लागू होगा। रेंडर स्केल: सिर्फ़ Xbox लुक और रे ट्रेसिंग।", "अपना Discord ऐप ID (वैकल्पिक)");
        Add("id", "Bahasa Indonesia",
            "Pilih bahasa", "Lanjut", "MAINKAN", "HENTIKAN", "Memulai...", "Berjalan", "Siap", "Folder game", "Telusuri...",
            "game_scarlett_master.exe tidak ada di folder ini", "Layar penuh tanpa bingkai", "Penghitung FPS (F3 menyembunyikan)", "Tampilkan di Discord",
            "ID Aplikasi Discord", "Profil Series X (RAM lebih banyak)", "Buka log", "Bahasa", "Periksa pembaruan",
            "Versi {0} tersedia (Anda memakai {1}). Perbarui sekarang?", "Anda memakai versi terbaru.", "Pembaruan gagal: {0}",
            "Mengunduh pembaruan...", "Saat pertama dijalankan, shader dikompilasi dan bisa memakan beberapa menit.", "Game ditutup.",
            "Game tertutup karena galat. Buka log untuk detail.", "Pilih folder yang berisi game_scarlett_master.exe",
            "Tidak termasuk file game. Anda perlu salinan sendiri.", "victory.exe tidak ditemukan di samping launcher.", "OPSI",
            "Tutup game sebelum memperbarui.", "Perbarui", "Nanti",
            "Game tidak dapat dimulai:\n\n{0}", "Prosesor ini tidak memiliki AVX2 yang dibutuhkan game Xbox Series, jadi tidak bisa menjalankan game (misalnya Intel Xeon E5 v1/v2, Core generasi ke-2/ke-3, AMD FX).",
            "Grafis", "Performa", "Seimbang", "Tampilan Xbox", "Ray tracing", "Batas FPS", "30 (game)", "Profil Series S, cahaya datar. Paling cepat (~25 fps).", "Series S dengan cahaya gaya Xbox (~23 fps).", "Series X, paling mirip konsol (~20 fps, RAM lebih banyak).", "Ray tracing seperti di Series X. Sangat lambat (~10 fps).", "Di PC-mu: sekitar {0} fps (perkiraan).", "RAM kurang untuk mode ini: akan patah-patah.",
            "Pengaturan lain", "LAYAR", "GAMBAR", "KONTROL", "PELUNCUR", "Bawaan", "Aktif", "Mati", "Rendah", "Sedang", "Tinggi", "Resolusi", "Layar penuh asli", "Penghalusan", "Bawaan game", "Skala render", "Pantulan", "Hanya air", "Semua", "Tidak ada", "Cahaya", "Datar", "Dinamis", "Cahaya malam", "Tunggu shader", "Lebih sedikit patah", "Lebih sedikit pop-in", "Prioritas", "Normal", "Inti cepat", "Lebih banyak thread", "Mode efisiensi", "Memori tekstur", "Kontroler", "Digabung", "Terpisah", "Hanya keyboard", "Saat bermain", "Tidak melakukan apa-apa", "Kecilkan", "Log", "Hanya peringatan", "Hanya kesalahan", "Hapus cache shader", "Hapus cache shader? Saat mulai berikutnya shader dikompilasi lagi (beberapa menit).", "Cache shader dihapus.", "Atur ulang", "Klik untuk mengubah, klik kanan untuk kembali. Berlaku saat bermain berikutnya. Skala render: hanya Tampilan Xbox dan Ray tracing.", "ID aplikasi Discord sendiri (opsional)");
        Add("vi", "Tiếng Việt",
            "Chọn ngôn ngữ", "Tiếp tục", "CHƠI", "DỪNG", "Đang khởi động...", "Đang chạy", "Sẵn sàng", "Thư mục game", "Duyệt...",
            "Không có game_scarlett_master.exe trong thư mục này", "Toàn màn hình không viền", "Bộ đếm FPS (F3 để ẩn)", "Hiển thị trên Discord",
            "ID ứng dụng Discord", "Cấu hình Series X (dùng nhiều RAM hơn)", "Mở nhật ký", "Ngôn ngữ", "Kiểm tra cập nhật",
            "Đã có phiên bản {0} (bạn đang dùng {1}). Cập nhật ngay?", "Bạn đang dùng phiên bản mới nhất.", "Cập nhật thất bại: {0}",
            "Đang tải bản cập nhật...", "Lần chạy đầu tiên sẽ biên dịch shader và có thể mất vài phút.", "Game đã đóng.",
            "Game đã đóng do lỗi. Mở nhật ký để xem chi tiết.", "Chọn thư mục chứa game_scarlett_master.exe",
            "Không kèm tệp game. Bạn cần bản sao của riêng mình.", "Không tìm thấy victory.exe cạnh trình khởi chạy.", "TÙY CHỌN",
            "Hãy đóng game trước khi cập nhật.", "Cập nhật", "Để sau",
            "Không thể khởi động game:\n\n{0}", "Bộ xử lý này không có AVX2 mà game Xbox Series cần, nên không thể chạy game (ví dụ Intel Xeon E5 v1/v2, Core thế hệ 2/3, AMD FX).",
            "Đồ họa", "Hiệu năng", "Cân bằng", "Giống Xbox", "Dò tia", "Giới hạn FPS", "30 (game)", "Hồ sơ Series S, ánh sáng phẳng. Nhanh nhất (~25 fps).", "Series S với ánh sáng kiểu Xbox (~23 fps).", "Series X, giống máy console nhất (~20 fps, tốn RAM hơn).", "Dò tia như trên Series X. Rất chậm (~10 fps).", "Trên PC của bạn: khoảng {0} fps (ước tính).", "Không đủ RAM cho chế độ này: sẽ bị giật.",
            "Cài đặt khác", "HIỂN THỊ", "HÌNH ẢNH", "ĐIỀU KHIỂN", "TRÌNH KHỞI CHẠY", "Mặc định", "Bật", "Tắt", "Thấp", "Vừa", "Cao", "Độ phân giải", "Toàn màn hình thật", "Khử răng cưa", "Của game", "Tỉ lệ render", "Phản chiếu", "Chỉ mặt nước", "Tất cả", "Không", "Ánh sáng", "Phẳng", "Động", "Ánh sáng ban đêm", "Chờ shader", "Ít giật hơn", "Ít pop-in hơn", "Ưu tiên", "Bình thường", "Nhân nhanh", "Nhiều luồng hơn", "Chế độ hiệu quả", "Bộ nhớ texture", "Tay cầm", "Gộp chung", "Riêng", "Chỉ bàn phím", "Khi chơi", "Không làm gì", "Thu nhỏ", "Nhật ký", "Chỉ cảnh báo", "Chỉ lỗi", "Xóa bộ nhớ đệm shader", "Xóa bộ nhớ đệm shader? Lần khởi động sau sẽ biên dịch lại (vài phút).", "Đã xóa bộ nhớ đệm shader.", "Đặt lại", "Nhấp để đổi, nhấp chuột phải để quay lại. Áp dụng từ lần chơi sau. Tỉ lệ render: chỉ cho Kiểu Xbox và Ray tracing.", "ID ứng dụng Discord riêng (tùy chọn)");
        Add("th", "ไทย",
            "เลือกภาษา", "ดำเนินการต่อ", "เล่น", "หยุด", "กำลังเริ่ม...", "กำลังทำงาน", "พร้อม", "โฟลเดอร์เกม", "เรียกดู...",
            "ไม่มี game_scarlett_master.exe ในโฟลเดอร์นี้", "เต็มจอแบบไร้ขอบ", "ตัวนับ FPS (F3 เพื่อซ่อน)", "แสดงใน Discord",
            "Application ID ของ Discord", "โปรไฟล์ Series X (ใช้ RAM มากขึ้น)", "เปิดบันทึก", "ภาษา", "ตรวจหาอัปเดต",
            "มีเวอร์ชัน {0} แล้ว (คุณใช้ {1}) อัปเดตตอนนี้หรือไม่?", "คุณใช้เวอร์ชันล่าสุดแล้ว", "อัปเดตไม่สำเร็จ: {0}",
            "กำลังดาวน์โหลดอัปเดต...", "การเริ่มครั้งแรกจะคอมไพล์เชเดอร์และอาจใช้เวลาหลายนาที", "เกมปิดแล้ว",
            "เกมปิดเพราะเกิดข้อผิดพลาด เปิดบันทึกเพื่อดูรายละเอียด", "เลือกโฟลเดอร์ที่มี game_scarlett_master.exe",
            "ไม่มีไฟล์เกมรวมอยู่ คุณต้องมีสำเนาของคุณเอง", "ไม่พบ victory.exe ข้างตัวเปิดเกม", "ตัวเลือก",
            "ปิดเกมก่อนอัปเดต", "อัปเดต", "ภายหลัง",
            "ไม่สามารถเริ่มเกมได้:\n\n{0}", "โปรเซสเซอร์นี้ไม่รองรับ AVX2 ที่เกม Xbox Series ต้องใช้ จึงไม่สามารถเล่นเกมได้ (เช่น Intel Xeon E5 v1/v2, Core รุ่นที่ 2/3, AMD FX)",
            "กราฟิก", "ประสิทธิภาพ", "สมดุล", "แบบ Xbox", "เรย์เทรซิง", "จำกัด FPS", "30 (เกม)", "โปรไฟล์ Series S แสงเรียบ เร็วที่สุด (~25 fps)", "Series S พร้อมแสงสไตล์ Xbox (~23 fps)", "Series X ใกล้เคียงคอนโซลที่สุด (~20 fps ใช้ RAM มากขึ้น)", "เรย์เทรซิงแบบ Series X ช้ามาก (~10 fps)", "บนพีซีของคุณ: ประมาณ {0} fps (โดยประมาณ)", "RAM ไม่พอสำหรับโหมดนี้: จะมีอาการกระตุก",
            "การตั้งค่าเพิ่มเติม", "หน้าจอ", "ภาพ", "การควบคุม", "ตัวเปิดเกม", "ค่าเริ่มต้น", "เปิด", "ปิด", "ต่ำ", "กลาง", "สูง", "ความละเอียด", "เต็มจอจริง", "การลดรอยหยัก", "ของเกม", "สเกลเรนเดอร์", "การสะท้อน", "เฉพาะน้ำ", "ทั้งหมด", "ไม่มี", "แสง", "เรียบ", "ไดนามิก", "แสงกลางคืน", "รอเชเดอร์", "กระตุกน้อยลง", "ป๊อปอินน้อยลง", "ลำดับความสำคัญ", "ปกติ", "คอร์เร็ว", "เธรดมากขึ้น", "โหมดประหยัด", "หน่วยความจำเท็กซ์เจอร์", "จอย", "รวมกัน", "แยกกัน", "คีย์บอร์ดเท่านั้น", "ขณะเล่น", "ไม่ต้องทำอะไร", "ย่อหน้าต่าง", "บันทึก", "เฉพาะคำเตือน", "เฉพาะข้อผิดพลาด", "ล้างแคชเชเดอร์", "ลบแคชเชเดอร์หรือไม่? การเปิดครั้งถัดไปจะคอมไพล์ใหม่ (ไม่กี่นาที)", "ลบแคชเชเดอร์แล้ว", "รีเซ็ต", "คลิกเพื่อเปลี่ยน คลิกขวาเพื่อย้อนกลับ มีผลในการเล่นครั้งถัดไป สเกลเรนเดอร์: เฉพาะลุค Xbox และ Ray tracing", "ID แอป Discord ของคุณเอง (ไม่บังคับ)");
        Add("sv", "Svenska",
            "Välj språk", "Fortsätt", "SPELA", "STOPPA", "Startar...", "Körs", "Redo", "Spelmapp", "Bläddra...",
            "game_scarlett_master.exe finns inte i den här mappen", "Kantlös helskärm", "FPS-räknare (F3 döljer)", "Visa i Discord",
            "Discord-applikations-ID", "Series X-profil (mer RAM)", "Öppna logg", "Språk", "Sök efter uppdateringar",
            "Version {0} finns (du har {1}). Uppdatera nu?", "Du har den senaste versionen.", "Uppdateringen misslyckades: {0}",
            "Laddar ner uppdatering...", "Första starten kompilerar shaders och kan ta några minuter.", "Spelet stängdes.",
            "Spelet stängdes med ett fel. Öppna loggen för detaljer.", "Välj mappen som innehåller game_scarlett_master.exe",
            "Inga spelfiler ingår. Du behöver en egen kopia.", "victory.exe hittades inte bredvid startprogrammet.", "ALTERNATIV",
            "Stäng spelet innan du uppdaterar.", "Uppdatera", "Senare",
            "Spelet kunde inte starta:\n\n{0}", "Den här processorn saknar AVX2, som Xbox Series-spel kräver, och kan därför inte köra spelet (till exempel Intel Xeon E5 v1/v2, Core generation 2/3, AMD FX).",
            "Grafik", "Prestanda", "Balanserad", "Xbox-look", "Strålspårning", "FPS-gräns", "30 (spelet)", "Series S-profil, platt ljus. Snabbast (~25 fps).", "Series S med ljus i Xbox-stil (~23 fps).", "Series X, närmast konsolen (~20 fps, mer RAM).", "Strålspårning som på Series X. Mycket långsamt (~10 fps).", "På din dator: cirka {0} fps (uppskattning).", "För lite RAM för det här läget: räkna med hack.",
            "Fler inställningar", "SKÄRM", "BILD", "KONTROLLER", "STARTPROGRAM", "Standard", "På", "Av", "Låg", "Medel", "Hög", "Upplösning", "Äkta helskärm", "Utjämning", "Spelets egen", "Renderingsskala", "Reflektioner", "Bara vatten", "Alla", "Inga", "Ljus", "Platt", "Dynamiskt", "Nattljus", "Väntan på shaders", "Färre hack", "Mindre pop-in", "Prioritet", "Normal", "Snabba kärnor", "Fler trådar", "Effektivitetsläge", "Texturminne", "Handkontroll", "Kombinerade", "Separata", "Bara tangentbord", "När du spelar", "Gör ingenting", "Minimera", "Logg", "Bara varningar", "Bara fel", "Rensa shadercache", "Radera shadercachen? Nästa start kompilerar om dem (några minuter).", "Shadercachen raderad.", "Återställ", "Klicka för att ändra, högerklicka för att gå tillbaka. Gäller nästa gång du spelar. Renderingsskala: bara Xbox-look och strålspårning.", "Eget Discord-app-ID (valfritt)");
        Add("cs", "Čeština",
            "Vyberte jazyk", "Pokračovat", "HRÁT", "ZASTAVIT", "Spouštění...", "Běží", "Připraveno", "Složka hry", "Procházet...",
            "V této složce není game_scarlett_master.exe", "Celá obrazovka bez okrajů", "Počítadlo FPS (F3 skryje)", "Zobrazit v Discordu",
            "ID aplikace Discord", "Profil Series X (více RAM)", "Otevřít protokol", "Jazyk", "Zkontrolovat aktualizace",
            "Je dostupná verze {0} (máte {1}). Aktualizovat nyní?", "Máte nejnovější verzi.", "Aktualizace selhala: {0}",
            "Stahování aktualizace...", "První spuštění kompiluje shadery a může trvat několik minut.", "Hra byla ukončena.",
            "Hra skončila s chybou. Podrobnosti najdete v protokolu.", "Vyberte složku obsahující game_scarlett_master.exe",
            "Neobsahuje soubory hry. Potřebujete vlastní kopii.", "Vedle spouštěče nebyl nalezen victory.exe.", "MOŽNOSTI",
            "Před aktualizací hru zavřete.", "Aktualizovat", "Později",
            "Hru se nepodařilo spustit:\n\n{0}", "Tento procesor nemá AVX2, které hry pro Xbox Series potřebují, takže hru nespustí (například Intel Xeon E5 v1/v2, Core 2./3. generace, AMD FX).",
            "Grafika", "Výkon", "Vyvážené", "Vzhled Xbox", "Ray tracing", "Limit FPS", "30 (hra)", "Profil Series S, ploché světlo. Nejrychlejší (~25 fps).", "Series S se světlem ve stylu Xbox (~23 fps).", "Series X, nejblíže konzoli (~20 fps, více RAM).", "Ray tracing jako na Series X. Velmi pomalé (~10 fps).", "Na tvém PC: asi {0} fps (odhad).", "Málo RAM pro tento režim: počítej se záseky.",
            "Další nastavení", "OBRAZOVKA", "OBRAZ", "OVLÁDÁNÍ", "SPOUŠTĚČ", "Výchozí", "Zap", "Vyp", "Nízké", "Střední", "Vysoké", "Rozlišení", "Skutečná celá obrazovka", "Vyhlazování", "Herní", "Měřítko vykreslování", "Odrazy", "Jen voda", "Všechny", "Žádné", "Světlo", "Ploché", "Dynamické", "Noční světlo", "Čekání na shadery", "Méně záseků", "Méně doskakování", "Priorita", "Normální", "Rychlá jádra", "Více vláken", "Úsporný režim", "Paměť textur", "Ovladač", "Spojené", "Zvlášť", "Jen klávesnice", "Při hraní", "Nic nedělat", "Minimalizovat", "Protokol", "Jen varování", "Jen chyby", "Vymazat mezipaměť shaderů", "Smazat mezipaměť shaderů? Při dalším spuštění se znovu zkompilují (pár minut).", "Mezipaměť shaderů smazána.", "Obnovit", "Kliknutím změníš, pravým tlačítkem vrátíš. Platí od příští hry. Měřítko vykreslování: jen Vzhled Xbox a Ray tracing.", "Vlastní ID aplikace Discord (nepovinné)");
        Add("ro", "Română",
            "Alege limba", "Continuă", "JOACĂ", "OPREȘTE", "Se pornește...", "Rulează", "Gata", "Folderul jocului", "Răsfoiește...",
            "game_scarlett_master.exe nu se află în acest folder", "Ecran complet fără margini", "Contor FPS (F3 îl ascunde)", "Afișează în Discord",
            "ID aplicație Discord", "Profil Series X (mai multă RAM)", "Deschide jurnalul", "Limbă", "Caută actualizări",
            "Versiunea {0} este disponibilă (ai {1}). Actualizezi acum?", "Ai cea mai nouă versiune.", "Actualizarea a eșuat: {0}",
            "Se descarcă actualizarea...", "Prima pornire compilează shaderele și poate dura câteva minute.", "Jocul s-a închis.",
            "Jocul s-a închis cu o eroare. Deschide jurnalul pentru detalii.", "Selectează folderul care conține game_scarlett_master.exe",
            "Nu include fișierele jocului. Ai nevoie de propria copie.", "victory.exe nu a fost găsit lângă lansator.", "OPȚIUNI",
            "Închide jocul înainte de actualizare.", "Actualizează", "Mai târziu",
            "Jocul nu a putut porni:\n\n{0}", "Acest procesor nu are AVX2, de care au nevoie jocurile Xbox Series, deci nu poate rula jocul (de exemplu Intel Xeon E5 v1/v2, Core generația 2/3, AMD FX).",
            "Grafică", "Performanță", "Echilibrat", "Aspect Xbox", "Ray tracing", "Limită FPS", "30 (joc)", "Profil Series S, lumină plată. Cel mai rapid (~25 fps).", "Series S cu lumină în stil Xbox (~23 fps).", "Series X, cel mai aproape de consolă (~20 fps, mai multă RAM).", "Ray tracing ca pe Series X. Foarte lent (~10 fps).", "Pe PC-ul tău: în jur de {0} fps (estimare).", "RAM insuficient pentru acest mod: vor fi sacadări.",
            "Mai multe setări", "ECRAN", "IMAGINE", "CONTROALE", "LANSATOR", "Implicit", "Da", "Nu", "Scăzut", "Mediu", "Ridicat", "Rezoluție", "Ecran complet real", "Netezire", "A jocului", "Scară de randare", "Reflexii", "Doar apa", "Toate", "Niciuna", "Lumină", "Plată", "Dinamică", "Lumină de noapte", "Așteptare shadere", "Mai puține sacadări", "Mai puțin pop-in", "Prioritate", "Normală", "Nuclee rapide", "Mai multe fire", "Mod eficiență", "Memorie texturi", "Controler", "Combinate", "Separate", "Doar tastatura", "În timpul jocului", "Nu face nimic", "Minimizează", "Jurnal", "Doar avertismente", "Doar erori", "Șterge cache-ul de shadere", "Ștergi cache-ul de shadere? La următoarea pornire vor fi compilate din nou (câteva minute).", "Cache-ul de shadere a fost șters.", "Resetează", "Clic pentru a schimba, clic dreapta pentru înapoi. Se aplică data viitoare când joci. Scară de randare: doar Aspect Xbox și Ray tracing.", "ID propriu de aplicație Discord (opțional)");
        Add("hu", "Magyar",
            "Válassz nyelvet", "Tovább", "JÁTÉK", "LEÁLLÍTÁS", "Indítás...", "Fut", "Kész", "Játékmappa", "Tallózás...",
            "Ebben a mappában nincs game_scarlett_master.exe", "Keret nélküli teljes képernyő", "FPS-számláló (F3 elrejti)", "Megjelenítés Discordon",
            "Discord-alkalmazásazonosító", "Series X-profil (több RAM)", "Napló megnyitása", "Nyelv", "Frissítések keresése",
            "Elérhető a(z) {0} verzió (neked {1} van). Frissítesz most?", "A legújabb verzió van telepítve.", "A frissítés sikertelen: {0}",
            "Frissítés letöltése...", "Az első indítás shadereket fordít, és néhány percig tarthat.", "A játék bezárult.",
            "A játék hibával zárult be. A részleteket a naplóban találod.", "Válaszd ki a game_scarlett_master.exe-t tartalmazó mappát",
            "Játékfájlokat nem tartalmaz. Saját példány szükséges.", "A victory.exe nem található az indító mellett.", "BEÁLLÍTÁSOK",
            "Frissítés előtt zárd be a játékot.", "Frissítés", "Később",
            "A játék nem tudott elindulni:\n\n{0}", "Ez a processzor nem támogatja az Xbox Series játékokhoz szükséges AVX2-t, ezért nem tudja futtatni a játékot (például Intel Xeon E5 v1/v2, 2./3. generációs Core, AMD FX).",
            "Grafika", "Teljesítmény", "Kiegyensúlyozott", "Xbox-kinézet", "Sugárkövetés", "FPS-korlát", "30 (játék)", "Series S profil, lapos fény. A leggyorsabb (~25 fps).", "Series S Xbox-stílusú fénnyel (~23 fps).", "Series X, a konzolhoz legközelebb (~20 fps, több RAM).", "Sugárkövetés, mint a Series X-en. Nagyon lassú (~10 fps).", "A gépeden: kb. {0} fps (becslés).", "Kevés a RAM ehhez a módhoz: akadásokra számíts.",
            "További beállítások", "KIJELZŐ", "KÉP", "IRÁNYÍTÁS", "INDÍTÓ", "Alapértelmezett", "Be", "Ki", "Alacsony", "Közepes", "Magas", "Felbontás", "Valódi teljes képernyő", "Simítás", "A játéké", "Renderelési arány", "Tükröződések", "Csak víz", "Mind", "Egyik sem", "Fény", "Lapos", "Dinamikus", "Éjszakai fény", "Shader-várakozás", "Kevesebb akadás", "Kevesebb pop-in", "Prioritás", "Normál", "Gyors magok", "Több szál", "Hatékonysági mód", "Textúramemória", "Kontroller", "Összevont", "Külön", "Csak billentyűzet", "Játék közben", "Ne tegyen semmit", "Kis méret", "Napló", "Csak figyelmeztetések", "Csak hibák", "Shader-gyorsítótár törlése", "Törlöd a shader-gyorsítótárat? A következő indításkor újra lefordulnak (pár perc).", "Shader-gyorsítótár törölve.", "Visszaállítás", "Kattints a váltáshoz, jobb klikk a visszalépéshez. A következő játéktól érvényes. Renderelési arány: csak Xbox kinézet és sugárkövetés.", "Saját Discord-alkalmazásazonosító (nem kötelező)");
        Add("el", "Ελληνικά",
            "Επιλέξτε γλώσσα", "Συνέχεια", "ΠΑΙΞΕ", "ΔΙΑΚΟΠΗ", "Εκκίνηση...", "Εκτελείται", "Έτοιμο", "Φάκελος παιχνιδιού", "Αναζήτηση...",
            "Το game_scarlett_master.exe δεν υπάρχει σε αυτόν τον φάκελο", "Πλήρης οθόνη χωρίς πλαίσιο", "Μετρητής FPS (το F3 τον κρύβει)", "Εμφάνιση στο Discord",
            "Αναγνωριστικό εφαρμογής Discord", "Προφίλ Series X (περισσότερη RAM)", "Άνοιγμα αρχείου καταγραφής", "Γλώσσα", "Έλεγχος για ενημερώσεις",
            "Η έκδοση {0} είναι διαθέσιμη (έχετε την {1}). Ενημέρωση τώρα;", "Έχετε την τελευταία έκδοση.", "Η ενημέρωση απέτυχε: {0}",
            "Λήψη ενημέρωσης...", "Η πρώτη εκκίνηση μεταγλωττίζει shaders και μπορεί να διαρκέσει λίγα λεπτά.", "Το παιχνίδι έκλεισε.",
            "Το παιχνίδι έκλεισε με σφάλμα. Ανοίξτε το αρχείο καταγραφής.", "Επιλέξτε τον φάκελο που περιέχει το game_scarlett_master.exe",
            "Δεν περιλαμβάνονται αρχεία παιχνιδιού. Χρειάζεστε δικό σας αντίγραφο.", "Το victory.exe δεν βρέθηκε δίπλα στον εκκινητή.", "ΕΠΙΛΟΓΕΣ",
            "Κλείστε το παιχνίδι πριν την ενημέρωση.", "Ενημέρωση", "Αργότερα",
            "Το παιχνίδι δεν μπόρεσε να ξεκινήσει:\n\n{0}", "Αυτός ο επεξεργαστής δεν έχει AVX2, που χρειάζονται τα παιχνίδια Xbox Series, οπότε δεν μπορεί να τρέξει το παιχνίδι (π.χ. Intel Xeon E5 v1/v2, Core 2ης/3ης γενιάς, AMD FX).",
            "Γραφικά", "Απόδοση", "Ισορροπημένο", "Εμφάνιση Xbox", "Ιχνηλάτηση ακτίνων", "Όριο FPS", "30 (παιχνίδι)", "Προφίλ Series S, επίπεδος φωτισμός. Το πιο γρήγορο (~25 fps).", "Series S με φωτισμό τύπου Xbox (~23 fps).", "Series X, το πιο κοντά στην κονσόλα (~20 fps, περισσότερη RAM).", "Ιχνηλάτηση ακτίνων όπως στο Series X. Πολύ αργό (~10 fps).", "Στον υπολογιστή σου: περίπου {0} fps (εκτίμηση).", "Λίγη RAM για αυτή τη λειτουργία: θα υπάρχουν κολλήματα.",
            "Περισσότερες ρυθμίσεις", "ΟΘΟΝΗ", "ΕΙΚΟΝΑ", "ΧΕΙΡΙΣΜΟΣ", "ΕΚΚΙΝΗΣΗ", "Προεπιλογή", "Ναι", "Όχι", "Χαμηλό", "Μεσαίο", "Υψηλό", "Ανάλυση", "Πραγματική πλήρης οθόνη", "Εξομάλυνση", "Του παιχνιδιού", "Κλίμακα απόδοσης", "Αντανακλάσεις", "Μόνο νερό", "Όλες", "Καμία", "Φως", "Επίπεδο", "Δυναμικό", "Νυχτερινό φως", "Αναμονή shader", "Λιγότερα κολλήματα", "Λιγότερο pop-in", "Προτεραιότητα", "Κανονική", "Γρήγοροι πυρήνες", "Περισσότερα νήματα", "Λειτουργία απόδοσης", "Μνήμη υφών", "Χειριστήριο", "Μαζί", "Χωριστά", "Μόνο πληκτρολόγιο", "Κατά το παιχνίδι", "Τίποτα", "Ελαχιστοποίηση", "Αρχείο καταγραφής", "Μόνο προειδοποιήσεις", "Μόνο σφάλματα", "Εκκαθάριση cache shader", "Διαγραφή της cache των shader; Στην επόμενη εκκίνηση θα μεταγλωττιστούν ξανά (λίγα λεπτά).", "Η cache των shader διαγράφηκε.", "Επαναφορά", "Κλικ για αλλαγή, δεξί κλικ για επιστροφή. Ισχύει από το επόμενο παιχνίδι. Κλίμακα απόδοσης: μόνο Εμφάνιση Xbox και Ray tracing.", "Δικό σου ID εφαρμογής Discord (προαιρετικό)");
    }
}
