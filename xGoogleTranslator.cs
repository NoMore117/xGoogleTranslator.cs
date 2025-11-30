   public class xGoogleTranslator
   {
       /// <summary>
       /// Translates text using Google's online language tools.
       /// Copyright (c) 2010 Ravi Bhavnani
       /// License: Code Project Open License
       /// http://www.codeproject.com/info/cpol10.aspx
       /// </summary>

       /// <summary>
       /// Set Path To save Mp3 Sound file when Translate
       /// </summary>
       public string xPath_Of_Mp3Sound_File { get; set; } = "";
       public string xSrc_Text { get; set; } = "";
       public string xSrc_Language { get; set; } = "";
       public string xSrc_Mp3FileName { get; private set; } = "";

       public string xRlt_Text { get; private set; } = "";
       public string xRlt_Language { get; set; } = "";
       public string xRlt_Mp3FileName { get; private set; } = "";

       public bool xTranslate_Status_Resault { get; private set; } = false;
       #region Properties

       /// <summary>
       /// Gets the supported languages.
       /// </summary>
       public static IEnumerable<string> Languages
       {
           get
           {
               xGoogleTranslator.EnsureInitialized();
               return xGoogleTranslator._languageModeMap.Keys.OrderBy(p => p);
           }
       }

       // public DateTime xDatetime { get; set; } = DateTime.Now;

       /// <summary>
       /// Gets the time taken to perform the translation.
       /// </summary>
       public TimeSpan xTranslationTime { get; private set; }

       /// <summary>
       /// Gets the url used to speak the translation.
       /// </summary>
       /// <value>The url used to speak the translation.</value>
       private string TranslationSpeechUrl1 = "";
       /// <summary>
       /// Gets the url used to speak the translation.
       /// </summary>
       /// <value>The url used to speak the translation.</value>
       private string TranslationSpeechUrl2 = "";

       /// <summary>
       /// Gets the error.
       /// </summary>
       public Exception Error { get; private set; }

       #endregion

       #region Public methods

       /// <summary>
       /// Class Function 
       /// </summary>
       public void xDoTranslate()
       {
           // Initialize
           this.Error = null;
           this.TranslationSpeechUrl1 = null;
           this.TranslationSpeechUrl2 = null;
           this.xTranslationTime = TimeSpan.Zero;
           DateTime tmStart = DateTime.Now;
           string translation = string.Empty;
           xSrc_Mp3FileName = "";
           xRlt_Mp3FileName = "";
           xRlt_Text = "";
           xTranslate_Status_Resault = false;

           try
           {
               // Download translation  "https://translate.google.com/?hl=vi&sl=auto&tl=vi&text=" + sourceText +"&op=translate"
               string url = string.Format("https://translate.googleapis.com/translate_a/single?client=gtx&sl={0}&tl={1}&dt=t&q={2}",
                                           xGoogleTranslator.LanguageEnumToIdentifier(xSrc_Language),
                                           xGoogleTranslator.LanguageEnumToIdentifier(xRlt_Language),
                                           HttpUtility.UrlEncode(ReplaceLineBreaks(xSrc_Text)));


               System.Net.Http.HttpClient httpClient = new System.Net.Http.HttpClient();
               string result = httpClient.GetStringAsync(url).Result;
               var jsonData = new JavaScriptSerializer().Deserialize<List<dynamic>>(result);

               var translationItems = jsonData[0];
               translation = "";

               foreach (object item in translationItems)
               {
                   IEnumerable translationLineObject = item as IEnumerable;
                   IEnumerator translationLineString = translationLineObject.GetEnumerator();
                   translationLineString.MoveNext();
                   translation += string.Format(" {0}", Convert.ToString(translationLineString.Current));
               }
               if (translation.Length > 1) { translation = translation.Substring(1); }
           ;
               // And translation speech URL (Get Mp3 File)
               this.TranslationSpeechUrl1 = string.Format("https://translate.googleapis.com/translate_tts?ie=UTF-8&q={0}&tl={1}&total=1&idx=0&textlen={2}&client=gtx",
                                                              HttpUtility.UrlEncode(ReplaceLineBreaks(xSrc_Text)), xGoogleTranslator.LanguageEnumToIdentifier(xSrc_Language), translation.Length);

               // And translation speech URL (Get Mp3 File)
               this.TranslationSpeechUrl2 = string.Format("https://translate.googleapis.com/translate_tts?ie=UTF-8&q={0}&tl={1}&total=1&idx=0&textlen={2}&client=gtx",
                                                              HttpUtility.UrlEncode(ReplaceLineBreaks(translation)), xGoogleTranslator.LanguageEnumToIdentifier(xRlt_Language), translation.Length);

               // Return result
               this.xTranslationTime = DateTime.Now - tmStart;
               xRlt_Text = InsertLineBreaks(translation);
               xTranslate_Status_Resault = true;

               // Get MP3 File and Save To Path
               if (xPath_Of_Mp3Sound_File.Length > 0 && Directory.Exists(xPath_Of_Mp3Sound_File))
               {
                   // Get Mp3 file
                   xSrc_Mp3FileName = Path.Combine(xPath_Of_Mp3Sound_File, xGenerate_Mp3File(xSrc_Text));
                   WebClient client = new WebClient();
                   client.DownloadFileAsync(new Uri(this.TranslationSpeechUrl1), xSrc_Mp3FileName);
                   Thread.Sleep(1000); /// Waiting for file Complete download ==> Play

                   xRlt_Mp3FileName = Path.Combine(xPath_Of_Mp3Sound_File, xGenerate_Mp3File(xRlt_Text));
                   client.DownloadFileAsync(new Uri(this.TranslationSpeechUrl2), xRlt_Mp3FileName);
                   //Thread.Sleep(1000); /// Waiting for file Complete download ==> Play
               }


           }
           catch (Exception ex)
           {
               this.Error = ex;
           }
       }


       /// <summary>
       /// Static Function;
       /// If Successful
       /// Return List
       /// 0. resault Text;
       /// 1. Mp3Path Source Text;
       /// 2. Mp3Path Resault Text;
       /// 3. Date;
       /// 4. Time; 
       /// 5. Time Duration to translatetion;
       /// </summary>
       public static List<string> xDoTranslate(string psrc_Text, string psrc_Language, string prlt_Langeuge, string pmp3path)
       {
           List<string> list = new List<string>();
           // Initialize
           string _TranslationSpeechUrl1 = null;
           string _TranslationSpeechUrl2 = null;
           TimeSpan _xTranslationTime = TimeSpan.Zero;
           DateTime _tmStart = DateTime.Now;
           string _translation = string.Empty;
           string _xSrc_Mp3FileName = "";
           string _xRlt_Mp3FileName = "";
           string _xRlt_Text = "";
           bool _xTranslate_Status_Resault = false;

           try
           {
               // Download translation  "https://translate.google.com/?hl=vi&sl=auto&tl=vi&text=" + sourceText +"&op=translate"
               string url = string.Format("https://translate.googleapis.com/translate_a/single?client=gtx&sl={0}&tl={1}&dt=t&q={2}",
                                           xGoogleTranslator.LanguageEnumToIdentifier(psrc_Language),
                                           xGoogleTranslator.LanguageEnumToIdentifier(prlt_Langeuge),
                                           HttpUtility.UrlEncode(ReplaceLineBreaks(psrc_Text)));


               System.Net.Http.HttpClient httpClient = new System.Net.Http.HttpClient();
               string result = httpClient.GetStringAsync(url).Result;
               var jsonData = new JavaScriptSerializer().Deserialize<List<dynamic>>(result);

               var translationItems = jsonData[0];
               _translation = "";

               foreach (object item in translationItems)
               {
                   IEnumerable translationLineObject = item as IEnumerable;
                   IEnumerator translationLineString = translationLineObject.GetEnumerator();
                   translationLineString.MoveNext();
                   _translation += string.Format(" {0}", Convert.ToString(translationLineString.Current));
               }
               if (_translation.Length > 1) { _translation = _translation.Substring(1); }
           ;
               // And translation speech URL (Get Mp3 File)
               _TranslationSpeechUrl1 = string.Format("https://translate.googleapis.com/translate_tts?ie=UTF-8&q={0}&tl={1}&total=1&idx=0&textlen={2}&client=gtx",
                                                              HttpUtility.UrlEncode(ReplaceLineBreaks(psrc_Text)), xGoogleTranslator.LanguageEnumToIdentifier(psrc_Language), _translation.Length);

               // And translation speech URL (Get Mp3 File)
               _TranslationSpeechUrl2 = string.Format("https://translate.googleapis.com/translate_tts?ie=UTF-8&q={0}&tl={1}&total=1&idx=0&textlen={2}&client=gtx",
                                                              HttpUtility.UrlEncode(ReplaceLineBreaks(_translation)), xGoogleTranslator.LanguageEnumToIdentifier(prlt_Langeuge), _translation.Length);

               // Return result
               _xTranslationTime = DateTime.Now - _tmStart;
               _xRlt_Text = InsertLineBreaks(_translation);
               _xTranslate_Status_Resault = true;

               // Get MP3 File and Save To Path
               if (pmp3path.Length > 0 && Directory.Exists(pmp3path))
               {
                   // Get Mp3 file
                   _xSrc_Mp3FileName = Path.Combine(pmp3path, xGenerate_Mp3File(psrc_Text));
                   WebClient client = new WebClient();
                   client.DownloadFileAsync(new Uri(_TranslationSpeechUrl1), _xSrc_Mp3FileName);
                   Thread.Sleep(1000); /// Waiting for file Complete download ==> Play

                   _xRlt_Mp3FileName = Path.Combine(pmp3path, xGenerate_Mp3File(_xRlt_Text));
                   client.DownloadFileAsync(new Uri(_TranslationSpeechUrl2), _xRlt_Mp3FileName);
               }

               /// If Successful
               /// <summary>
               /// Return List
               /// 0. resault Text
               /// 1. Mp3Path Source Text
               /// 2. Mp3Path Resault Text
               /// 3. Date 
               /// 4. Time 
               /// 5. Time Duration to translatetion
               /// </summary>

               list.Add(_xRlt_Text); // 0
               list.Add(_xSrc_Mp3FileName); //1
               list.Add(_xRlt_Mp3FileName); // 2
               list.Add(DateTime.Now.ToShortDateString()); //3
               list.Add(DateTime.Now.ToShortTimeString());//4
               list.Add((string.Format("Translated in {0} mSec", (int)_xTranslationTime.TotalMilliseconds))); //5 
           }
           catch (Exception ex)
           {
               // If False
               list.Add(ex.Message);
           }
           return list;
       }

       /// <summary>
       /// Class function
       /// </summary>
       public void xClearMp3TempFile()
       {
           xClearMp3TempFile(xPath_Of_Mp3Sound_File);
       }
       /// <summary>
       /// Static Function
       /// </summary>
       /// <param name="_path"></param>
       public static void xClearMp3TempFile(string _path)
       {
           if (_path == "")
           {
               DirectoryInfo directoryInfo = new DirectoryInfo(_path);
               foreach (FileInfo file in directoryInfo.GetFiles())
               {
                   if (file.Name.Contains("xDoTranslate_"))
                   {
                       file.Delete();
                   }
               }
           }
       }

       public static bool xCheckForInternetConnection()
       {
           try
           {
               using (var client = new WebClient())
               using (var stream = client.OpenRead("http://www.google.com"))
               {
                   return true;
               }
           }
           catch
           {
               return false;
           }
       }

       #endregion

       #region Private methods
       private static string xGenerate_Mp3File(string ss)
       {
           string str = ss.Replace(Environment.NewLine, ";");
           if (str.Length >= 30)
           {
               str = ReplaceLineBreaks(str);
               str = str.Substring(0, 30) + "_" + DateTime.Now.ToShortDateString().Replace("/", "_") + "_" + DateTime.Now.ToShortTimeString().Replace(":", "_") + ".mp3";
           }
           else
           {
               str = ReplaceLineBreaks(str);
               str = str + "_" + DateTime.Now.ToShortDateString().Replace("/", "_") + "_" + DateTime.Now.ToShortTimeString().Replace(":", "_") + ".mp3";
           }
           return "xDoTranslate_" + str;
       }

       private static string ReplaceLineBreaks(string lines)
       {
           return lines.Replace("\r\n", ";")
                       .Replace("\r", ";")
                       .Replace("\n", ";")
                       .Replace("\n", ";");
       }
       private static string InsertLineBreaks(string lines)
       {
           string str = "";
           string[] arr = lines.Split(';');
           foreach (string line in arr)
           {
               str += line + "\n";
           }
           return str;
       }
       /// <summary>
       /// Converts a language to its identifier.
       /// </summary>
       /// <param name="language">The language."</param>
       /// <returns>The identifier or <see cref="string.Empty"/> if none.</returns>
       private static string LanguageEnumToIdentifier(string language)
       {
           string mode = string.Empty;
           xGoogleTranslator.EnsureInitialized();
           xGoogleTranslator._languageModeMap.TryGetValue(language, out mode);
           return mode;
       }

       /// <summary>
       /// Ensures the xGoogleTranslator has been initialized.
       /// </summary>
       private static void EnsureInitialized()
       {
           if (xGoogleTranslator._languageModeMap == null)
           {
               xGoogleTranslator._languageModeMap = new Dictionary<string, string>();
               xGoogleTranslator._languageModeMap.Add("Auto-detect Language", "auto");
               xGoogleTranslator._languageModeMap.Add("Afrikaans", "af");
               xGoogleTranslator._languageModeMap.Add("Albanian", "sq");
               xGoogleTranslator._languageModeMap.Add("Arabic", "ar");
               xGoogleTranslator._languageModeMap.Add("Armenian", "hy");
               xGoogleTranslator._languageModeMap.Add("Azerbaijani", "az");
               xGoogleTranslator._languageModeMap.Add("Basque", "eu");
               xGoogleTranslator._languageModeMap.Add("Belarusian", "be");
               xGoogleTranslator._languageModeMap.Add("Bengali", "bn");
               xGoogleTranslator._languageModeMap.Add("Bulgarian", "bg");
               xGoogleTranslator._languageModeMap.Add("Catalan", "ca");
               xGoogleTranslator._languageModeMap.Add("Chinese", "zh-CN");
               xGoogleTranslator._languageModeMap.Add("Croatian", "hr");
               xGoogleTranslator._languageModeMap.Add("Czech", "cs");
               xGoogleTranslator._languageModeMap.Add("Danish", "da");
               xGoogleTranslator._languageModeMap.Add("Dutch", "nl");
               xGoogleTranslator._languageModeMap.Add("English", "en");
               xGoogleTranslator._languageModeMap.Add("Esperanto", "eo");
               xGoogleTranslator._languageModeMap.Add("Estonian", "et");
               xGoogleTranslator._languageModeMap.Add("Filipino", "tl");
               xGoogleTranslator._languageModeMap.Add("Finnish", "fi");
               xGoogleTranslator._languageModeMap.Add("French", "fr");
               xGoogleTranslator._languageModeMap.Add("Galician", "gl");
               xGoogleTranslator._languageModeMap.Add("German", "de");
               xGoogleTranslator._languageModeMap.Add("Georgian", "ka");
               xGoogleTranslator._languageModeMap.Add("Greek", "el");
               xGoogleTranslator._languageModeMap.Add("Haitian Creole", "ht");
               xGoogleTranslator._languageModeMap.Add("Hebrew", "iw");
               xGoogleTranslator._languageModeMap.Add("Hindi", "hi");
               xGoogleTranslator._languageModeMap.Add("Hungarian", "hu");
               xGoogleTranslator._languageModeMap.Add("Icelandic", "is");
               xGoogleTranslator._languageModeMap.Add("Indonesian", "id");
               xGoogleTranslator._languageModeMap.Add("Irish", "ga");
               xGoogleTranslator._languageModeMap.Add("Italian", "it");
               xGoogleTranslator._languageModeMap.Add("Japanese", "ja");
               xGoogleTranslator._languageModeMap.Add("Korean", "ko");
               xGoogleTranslator._languageModeMap.Add("Lao", "lo");
               xGoogleTranslator._languageModeMap.Add("Latin", "la");
               xGoogleTranslator._languageModeMap.Add("Latvian", "lv");
               xGoogleTranslator._languageModeMap.Add("Lithuanian", "lt");
               xGoogleTranslator._languageModeMap.Add("Macedonian", "mk");
               xGoogleTranslator._languageModeMap.Add("Malay", "ms");
               xGoogleTranslator._languageModeMap.Add("Maltese", "mt");
               xGoogleTranslator._languageModeMap.Add("Norwegian", "no");
               xGoogleTranslator._languageModeMap.Add("Persian", "fa");
               xGoogleTranslator._languageModeMap.Add("Polish", "pl");
               xGoogleTranslator._languageModeMap.Add("Portuguese", "pt");
               xGoogleTranslator._languageModeMap.Add("Romanian", "ro");
               xGoogleTranslator._languageModeMap.Add("Russian", "ru");
               xGoogleTranslator._languageModeMap.Add("Serbian", "sr");
               xGoogleTranslator._languageModeMap.Add("Slovak", "sk");
               xGoogleTranslator._languageModeMap.Add("Slovenian", "sl");
               xGoogleTranslator._languageModeMap.Add("Spanish", "es");
               xGoogleTranslator._languageModeMap.Add("Swahili", "sw");
               xGoogleTranslator._languageModeMap.Add("Swedish", "sv");
               xGoogleTranslator._languageModeMap.Add("Tamil", "ta");
               xGoogleTranslator._languageModeMap.Add("Telugu", "te");
               xGoogleTranslator._languageModeMap.Add("Thai", "th");
               xGoogleTranslator._languageModeMap.Add("Turkish", "tr");
               xGoogleTranslator._languageModeMap.Add("Ukrainian", "uk");
               xGoogleTranslator._languageModeMap.Add("Urdu", "ur");
               xGoogleTranslator._languageModeMap.Add("Vietnamese", "vi");
               xGoogleTranslator._languageModeMap.Add("Welsh", "cy");
               xGoogleTranslator._languageModeMap.Add("Yiddish", "yi");
           }
       }
       /// <summary>
       /// The language to translation mode map.
       /// </summary>
       private static Dictionary<string, string> _languageModeMap;

       #endregion


   }
