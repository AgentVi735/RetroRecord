using RetroRecord.Engine.Chart;
using UnityEngine;

namespace RetroRecord.Library.Crates
{
    public class AlbumObject : CrateObject
    {
        public override CrateObjectType Type => CrateObjectType.Album;
        
        [SerializeField]
        private MeshRenderer m_meshRenderer;

        [SerializeField]
        private int m_materialIndexToReplace;
        
        public Album Album { get; private set; }

        public void Load(Album album)
        {
            Album = album;
            if (Album.Cover != null)
            {
                m_meshRenderer.materials[m_materialIndexToReplace].mainTexture = Album.Cover.texture;
                gameObject.SetActive(true);
            }
            else
            {
                Debug.LogWarning($"{Album.AlbumName} doesn't have a cover texture");
                gameObject.SetActive(false);
            }
        }
        
        public void Load(Album album, bool startFlipped)
        {
            Album = album;
            transform.localRotation = Quaternion.Euler(startFlipped ? m_settings.FlippedRotation : m_settings.DefaultRotation);
            if (Album.Cover != null)
                m_meshRenderer.materials[m_materialIndexToReplace].mainTexture = Album.Cover.texture;
            else
                Debug.LogWarning($"{Album.AlbumName} doesn't have a cover texture");
        }

        public CameraPosition GetPositon()
        {
            CameraPosition data = new()
            {
                position = transform.position
            };
            return data;
        }
    }
}