using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

namespace blox
{
    public class FlowerPotBlox : MonoBehaviour
    {
        [SerializeField] protected GameObject flowerpotGameObject;
        [SerializeField] protected GameObject flowerpotEmptyGameObject;
        [SerializeField] protected Transform plantAttach;
        [SerializeField] protected GameObject plantTriggerZone;
        [SerializeField] protected Transform plantPoint;

        [Header("Audio")] [SerializeField] private AudioClip plantSound;
        [SerializeField] private AudioClip transitionSound;
        private AudioSource audioSrc;

        private GameObject plantGameObject;
        public bool HasPlant { get; private set; }

        private bool selected;

        public bool Selected
        {
            get => selected;
            protected set
            {
                // if (plantGameObject)
                //     plantGameObject.SetActive(value);

                if (plantTriggerZone)
                    plantTriggerZone.SetActive(value);

                selected = value;
            }
        }

        private XRGrabInteractable xrGrabInteractable;

        private void Awake()
        {
            xrGrabInteractable = GetComponent<XRGrabInteractable>();
            audioSrc = GetComponent<AudioSource>();
        }

        private void OnEnable()
        {
            xrGrabInteractable.selectEntered.AddListener(OnSelectEntered);
            xrGrabInteractable.selectExited.AddListener(OnSelectExited);
        }

        private void OnDisable()
        {
            xrGrabInteractable.selectEntered.RemoveListener(OnSelectEntered);
            xrGrabInteractable.selectExited.RemoveListener(OnSelectExited);
        }

        private void OnCollisionEnter (Collision other) {
            if (other.gameObject.layer == LayerMask.NameToLayer("Ground") && Selected && HasPlant && counter <= 0f) {
                counter = 1f;
                var plant = Instantiate(plantGameObject, plantPoint.position, Quaternion.identity);
                plant.transform.localRotation = Quaternion.Euler(new Vector3(0, Random.Range(0f, 360f), 0));
                //!TODO plant add information through signs
                plant.AddComponent<Grow>();

                Vector3 contactPoint = other.GetContact(0).point;
                plant.transform.position = contactPoint;

                plant.transform.localScale *= 10f;
                Vector3 pos = plant.transform.position;
                pos.y += 0.1f;
                plant.transform.position = pos;
                
                audioSrc.PlayOneShot(plantSound);
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!Selected)
                return;

            var generatorZone = other.GetComponent<GeneratorZone>();
            if (!generatorZone)
                return;

            if (!HasPlant) SetPlantGameObject(generatorZone.Root);
        }

        private void SetPlantGameObject(Root root)
        {
            if (!root.HasBlox())
                return;

            plantGameObject = root.GetPlantGameObject();

            plantGameObject.transform.SetPositionAndRotation(plantAttach.position, plantAttach.rotation);

            plantGameObject.transform.localScale = plantAttach.localScale;
            plantGameObject.transform.SetParent(plantAttach);

            flowerpotGameObject.SetActive(true);
            flowerpotEmptyGameObject.SetActive(false);
            
            HasPlant = true;

            root.ClearAllBlox();
            
            audioSrc.PlayOneShot(transitionSound);
        }

        private void OnSelectEntered(SelectEnterEventArgs eventArgs)
        {
            if (eventArgs.interactorObject is XRDirectInteractor)
            {
                Selected = true;
                GetComponent<Rigidbody>().isKinematic = !Selected;
            }
        }

        private void OnSelectExited(SelectExitEventArgs eventArgs)
        {
            if (eventArgs.interactorObject is XRDirectInteractor)
            {
                Selected = false;
                GetComponent<Rigidbody>().isKinematic = !Selected;
            }
        }

        private float counter = 0f;
        void Update () {
            if (counter > 0f) counter -= Time.deltaTime;
        }
    }
}