using System.Collections;
using System.Collections.Generic;
using System.Linq;
using RetroRecord.Engine.Chart;
using RetroRecord.Engine.Settings;
using RetroRecord.General.Audio;
using RetroRecord.General.UI;
using RetroRecord.Library.Crates;
using RetroRecord.Library.UI.MainMenu;
using RetroRecord.Library.UI.Settings;
using RetroRecord.SaveManagement;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using AudioType = RetroRecord.General.Audio.AudioType;
using Random = UnityEngine.Random;

namespace RetroRecord.Library
{
    public class RecordStoreManager : MonoBehaviour
    {
        public static RecordStoreManager s_Instance;
        
        [SerializeField]
        private AlbumLibrary m_albumLibrary;

        [SerializeField]
        private EngineSettingsObj m_engineSettingsObj;

        [SerializeField]
        private AudioManager m_audioManager;
        
        [SerializeField]
        private CameraManager m_mainMenuCameraManager;
        
        [SerializeField]
        private CameraManager m_cameraManager;

        [SerializeField]
        private StoreDoor m_storeDoor;
        
        [SerializeField]
        private FadeManager m_fadeManager;

        [SerializeField]
        private LibraryInputManager m_libraryInputManager;

        [SerializeField]
        private MainMenuManager m_mainMenuManager;

        [SerializeField]
        private SettingsMenuManager m_settingsMenuManager;
        
        [SerializeField]
        private CrateManager m_crateManager;

        [SerializeField]
        private JukeboxPlayer m_jukeboxPlayer;

        [SerializeField]
        private Clock m_clock;

        [SerializeField]
        private Image m_backgroundImage;
        
        [SerializeField]
        private GameObject m_gameTexture;

        [SerializeField]
        private FpsDisplay m_fpsDisplay;

        [SerializeField]
        private VinylData m_defaultVinyl;

        [SerializeField]
        private Transform m_vinylParent;

        private GameObject m_vinylObject;

        [SerializeField]
        private AlbumObject m_currentAlbumObject;

        [SerializeField]
        private GameObject[] m_objectToHide;

        [SerializeField]
        private AlbumObject[] m_randomAlbums;

        private void Awake()
        {
            s_Instance = this;
            
            SaveManager.TryLoadSaves();
            m_settingsMenuManager.Load();
            m_audioManager.Initialize();
            OnSettingsUpdate();
            m_crateManager.Load();
            m_libraryInputManager.Toggle(false);
            m_libraryInputManager.Setup();
            SetRandomAlbums();
            m_jukeboxPlayer.Initialize();
            m_clock.Begin();
        }

        private void Start()
        {
            m_fadeManager.StartFade(true);
        }

        private void OnDestroy()
        {
            m_libraryInputManager.Dispose();
            SaveManager.Dispose(true);
        }

        private void SetRandomAlbums()
        {
            if (m_albumLibrary.Albums == null || m_albumLibrary.Albums.Length == 0)
                return;
            
            List<Album> availableAlbums = m_albumLibrary.Albums.ToList();
            foreach (AlbumObject albumObj in m_randomAlbums)
            {
                if (availableAlbums.Count == 0)
                    availableAlbums = m_albumLibrary.Albums.ToList();
                
                int idx = Random.Range(0, availableAlbums.Count);
                Album album = availableAlbums[idx];
                albumObj.Load(album);
                availableAlbums.RemoveAt(idx);
            }
        }

        public void OnStart()
        {
            StartCoroutine(OnStart_Internal());
        }

        private IEnumerator OnStart_Internal()
        {
            yield return m_storeDoor.OpenDoor();
            
            m_fadeManager.StartFade(false, EnterStore);
        }

        private void EnterStore()
        {
            m_cameraManager.gameObject.SetActive(true);
            m_mainMenuCameraManager.gameObject.SetActive(false);
            
            m_storeDoor.CloseDoor();
            
            m_fadeManager.StartFade(true, EnableLibrary);
        }

        private void EnableLibrary()
        {
            AudioManager.PlayOneShot(AudioType.StoreEnter);
            m_cameraManager.MoveCamera(m_crateManager.GetCurrentPosition());
            m_libraryInputManager.Toggle(true);
        }

        public void OnSelectSong() => StartCoroutine(OnSelectSong_Internal());

        private IEnumerator OnSelectSong_Internal()
        {
            m_clock.Stop();
            m_jukeboxPlayer.FadeVolume(true);
            m_libraryInputManager.Toggle(false);

            VinylData vinylData = m_defaultVinyl;
            if (m_engineSettingsObj.Song.SongInfo.Album.Vinyl != null)
                vinylData = m_engineSettingsObj.Song.SongInfo.Album.Vinyl;

            m_vinylObject = Instantiate(vinylData.VinylPrefab, m_vinylParent);
            
            m_currentAlbumObject.Load(m_engineSettingsObj.Song.SongInfo.Album);
            
            yield return StartCoroutine(m_cameraManager.MoveToTurntable());
            yield return null;
            
            CaptureBackground(m_cameraManager.Camera);
        }

        private void CaptureBackground(Camera cam)
        {
            List<DisplayInfo> displayLayout = new();
            Screen.GetDisplayLayout(displayLayout);

            int width = displayLayout[cam.targetDisplay].width;
            int height = displayLayout[cam.targetDisplay].height;


            RenderTexture renderTexture = new(
                width,
                height,
                24,
                RenderTextureFormat.ARGB32
            )
            {
                antiAliasing = 1
            };

            RenderTexture previousTarget = cam.targetTexture;
            CameraClearFlags previousClearFlags = cam.clearFlags;
            Color previousBackgroundColor = cam.backgroundColor;

            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0, 0, 0, 0);
            cam.targetTexture = renderTexture;

            cam.Render();

            RenderTexture previousActive = RenderTexture.active;
            RenderTexture.active = renderTexture;

            Texture2D screenshot = new(
                width,
                height,
                TextureFormat.RGBA32,
                false
            );

            screenshot.ReadPixels(
                new Rect(0, 0, width, height),
                0,
                0
            );

            screenshot.Apply();

            byte[] pngData = screenshot.EncodeToPNG();

            Texture2D tex = new(1, 1);
            tex.LoadImage(pngData);
            var sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height),
                new Vector2(tex.width / 2f, tex.height / 2f));
            m_backgroundImage.sprite = sprite;

            cam.targetTexture = previousTarget;
            cam.clearFlags = previousClearFlags;
            cam.backgroundColor = previousBackgroundColor;

            RenderTexture.active = previousActive;

            DestroyImmediate(screenshot);
            renderTexture.Release();
            DestroyImmediate(renderTexture);

            m_backgroundImage.gameObject.SetActive(true);
            StartCoroutine(LoadGame());
        }

        private IEnumerator LoadGame()
        {
            m_backgroundImage.gameObject.SetActive(true);
            AudioManager.PlayOneShot(AudioType.VinylPlay);
            foreach (GameObject obj in m_objectToHide)
                obj.SetActive(false);
            yield return SceneManager.LoadSceneAsync(1, LoadSceneMode.Additive);
            m_gameTexture.SetActive(true);
        }

        public void OnEndSong() => StartCoroutine(OnEndSong_Internal());

        private IEnumerator OnEndSong_Internal()
        {
            m_gameTexture.SetActive(false);
            yield return SceneManager.UnloadSceneAsync(1);
            m_libraryInputManager.UnselectAlbum();
            foreach (GameObject obj in m_objectToHide)
                obj.SetActive(true);
            SetRandomAlbums();
            m_backgroundImage.gameObject.SetActive(false);
            m_jukeboxPlayer.ResetQueue();
            m_jukeboxPlayer.FadeVolume(false);
            m_clock.Begin();
            yield return StartCoroutine(m_cameraManager.MoveCamera_Coroutine(m_crateManager.GetCurrentPosition()));
            m_libraryInputManager.Toggle(true);
            Destroy(m_vinylObject);
        }

        public void DisableLibrary()
        {
            m_libraryInputManager.Toggle(false);
            m_fadeManager.StartFade(false, LeaveStore);
        }

        private void LeaveStore()
        {
            m_cameraManager.gameObject.SetActive(false);
            m_mainMenuCameraManager.gameObject.SetActive(true);
            m_mainMenuManager.Toggle(true);
            
            m_fadeManager.StartFade(true);
        }

        public void OnQuit()
        {
            m_fadeManager.StartFade(false, ExitGame);
        }

        private static void ExitGame()
        {
#if UNITY_EDITOR
            EditorApplication.ExitPlaymode();
#else
            Application.Quit();
#endif
        }

        public void OnMusicVolumeChange()
        {
            m_jukeboxPlayer.UpdateVolume();
        }

        public void OnSettingsUpdate()
        {
            LimitFps(SaveManager.SettingsData.FpsLimit);
            m_fpsDisplay.Toggle(SaveManager.SettingsData.ShowFps);
        }

        private static void LimitFps(int value)
        {
            if (value <= 0)
                Application.targetFrameRate = -1;
            else
                Application.targetFrameRate = value;
        }
    }
}
