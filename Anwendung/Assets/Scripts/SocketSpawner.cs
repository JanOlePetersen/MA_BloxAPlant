using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using System.Collections;

[RequireComponent(typeof(XRSocketInteractor))]
public class SocketSpawner : MonoBehaviour
{
    [SerializeField] private XRGrabInteractable grabInteractablePrefab;

    private XRSocketInteractor socketInteractor;

    private void Awake()
    {
        socketInteractor = GetComponent<XRSocketInteractor>();
        Application.quitting += () => socketInteractor.selectExited.RemoveListener(OnSelectExited);
    }

    private void Start() => TrySpawn();

    private void OnEnable() => socketInteractor.selectExited.AddListener(OnSelectExited);

    private void OnDisable() => socketInteractor.selectExited.RemoveListener(OnSelectExited);

    private void OnSelectExited(SelectExitEventArgs eventArgs) => TrySpawn();

    private void TrySpawn()
    {
        if (socketInteractor.hasSelection || !grabInteractablePrefab)
            return;

        StartCoroutine(SpawnAndInsert());
    }

    private IEnumerator SpawnAndInsert()
    {
        GameObject newObj = Instantiate(grabInteractablePrefab.gameObject, socketInteractor.attachTransform.position, socketInteractor.attachTransform.rotation);
        yield return null; // Let the object initialize

        if (newObj.TryGetComponent(out IXRSelectInteractable interactable))
        {
            socketInteractor.StartManualInteraction(interactable);
        }
    }
}
