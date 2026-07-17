using UnityEngine;

public class ClubManager : MonoBehaviour
{
    [SerializeField] private GameObject clubPrefab;
    [SerializeField] private Transform clubHolder;

    [Header("Club Spawn Transform")]
    [SerializeField] private Vector3 clubLocalPosition = new Vector3(0.18f, -0.05f, 0f);
    [SerializeField] private Vector3 clubLocalRotation = new Vector3(0f, 0f, 55f);
    [SerializeField] private Vector3 clubLocalScale = new Vector3(0.203f, 0.238f, 1f);

    private GameObject _currentClub;
    private bool _hasClub;
    private int _clubLevel;
    private int _damage;

    public bool HasClub => _hasClub;
    public int ClubLevel => _clubLevel;
    public int Damage => _damage;
    public Transform ClubHolder => clubHolder;

    public void CraftOrUpgradeClub()
    {
        if (!_hasClub)
        {
            CraftClub();
            return;
        }

        UpgradeClub();
    }

    private void CraftClub()
    {
        if (clubPrefab == null)
        {
            Debug.LogWarning("Club prefab is missing!");
            return;
        }

        if (clubHolder == null)
        {
            Debug.LogWarning("Club holder is missing!");
            return;
        }

        _currentClub = Instantiate(clubPrefab, clubHolder);

        _currentClub.transform.localPosition = clubLocalPosition;
        _currentClub.transform.localRotation = Quaternion.Euler(clubLocalRotation);
        _currentClub.transform.localScale = clubLocalScale;

        _hasClub = true;
        _clubLevel = 1;
        _damage = 2;

        Debug.Log("Wooden Club Crafted! Level: " + _clubLevel + " Damage: " + _damage);
    }

    private void UpgradeClub()
    {
        _clubLevel++;
        _damage++;

        Debug.Log("Club Upgraded! Level: " + _clubLevel + " Damage: " + _damage);
    }
}