using UnityEngine;
using YNQ;
using YNQ.InteractionSystem;

public class DoorLock : ALock
{
    [SerializeField] private LockKey _keyFront;
    [SerializeField] private LockKey _keyBack;
    [SerializeField] private Transform blockade;
    [SerializeField] private Vector3 blockadePosMin;
    [SerializeField] private Vector3 blockadePosMax;
    [SerializeField] private SoundBank soundBank;
    [SerializeField, SoundName(nameof(soundBank))] private string insertAudioSound;

    private Collider _collider;
    
    public override InteractionType Type => InteractionType.Short;
    public override InteractionTag Tag => InteractionTag.DoorKey;

    private void Awake()
    {
        _collider = GetComponent<Collider>();
    }

    public override void ToggleLock(bool open)
    {
        _keyBack.ForceRotation(open);
        _keyFront.ForceRotation(open);
        MoveBlockade(open ? 0 : 1);
    }

    protected override void OnKeyMatch(InteractionContext context)
    {
        _collider.enabled = false;
        enabled = false;
        
        AudioManager.PlayOneShot(soundBank[insertAudioSound], transform.position);
        
        if(Vector3.Dot(transform.forward, context.Player.forward) > 0)
            _keyFront.gameObject.SetActive(true);
        else
            _keyBack.gameObject.SetActive(true);
    }

    public void MoveBlockade(float t)
    {
        blockade.localPosition = Vector3.Lerp(blockadePosMin, blockadePosMax, t);
    }

    public override void InteractionUpdate(InteractionContext context) { }

    public override void EndInteraction() { }
}
