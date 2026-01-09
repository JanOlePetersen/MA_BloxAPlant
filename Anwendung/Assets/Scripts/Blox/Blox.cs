using blox.procedural;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.XR.Interaction.Toolkit;


namespace blox
{
    public class Blox : MonoBehaviour
    {
        private XRGrabInteractable grabInteractable;
        [HideInInspector] public InteractionManager interactionManager;

        [SerializeField] protected GameObject bloxGameObject;
        [SerializeField] protected GameObject transparentGameObject;
        public GameObject plantGameObject;
        public GameObject[] blossomGameObjects;
        public GameObject BloxGameObject => bloxGameObject;
        public GameObject[] BlossomGameObjects => blossomGameObjects;
        public GameObject PlantGameObject => plantGameObject;
        public SelectionActivation interactions;

        private  Vector3 startingPos;
        private  Vector3 startingRot;

        [HideInInspector] public bool onFlower = false;

        [SerializeField] private AudioClip scalingSound;
        public float scaleVal = 1f;
        
        [FormerlySerializedAs("bezierStart")] [SerializeField]
        protected CubicBezierPart bezierStartRoot;

        [SerializeField] protected CubicBezierPart bezierStartConnector;

        [SerializeField] private BezierMeshGenerator bezierMeshGeneratorPrefab;
        protected BezierMeshGenerator bezierMeshGenerator;

        public BezierMeshGenerator BezierMeshGenerator => bezierMeshGenerator;

        protected Rigidbody rb;
        protected BoxCollider boxCollider;

        public bool Selected { get; protected set; }
        public bool InGeneratorZone { get; protected set; }
        public bool ConnectedToRoot { get; protected set; }

        public bool wasPickedUp = false;


        
        [Header("Audio")] [SerializeField] protected AudioClip addBloxSound;
        [SerializeField] private AudioClip transitionSound;
        protected AudioSource audioSrc;

        public ParticleSystem system;

        private void Awake()
        {
            interactionManager = GameObject.Find("InteractionManager").transform.GetComponent<InteractionManager>();
            interactionManager.Add(interactions);
            foreach(SelectionActivation interaction in interactions.others) {
                interactionManager.Add(interaction);
            }
            grabInteractable = GetComponent<XRGrabInteractable>();
            if (grabInteractable != null)
            {
                grabInteractable.selectEntered.AddListener(OnSelectEntered);
                grabInteractable.selectEntered.AddListener(OnSelectExit);
                grabInteractable.selectEntered.AddListener(OnGrabbed);
            }


            startingPos = plantGameObject.transform.localPosition;
            startingRot = plantGameObject.transform.localEulerAngles;
            rb = GetComponent<Rigidbody>();
            boxCollider = GetComponent<BoxCollider>();
            bezierMeshGenerator = Instantiate(bezierMeshGeneratorPrefab, Vector3.zero, Quaternion.identity);
            SetBezierStartToRoot();
            bezierMeshGenerator.gameObject.SetActive(false);
            audioSrc = GetComponent<AudioSource>();
            transparentGameObject.SetActive(false);
        }

        private void OnDisable(){
            interactionManager.Remove(interactions);
        }

        private float counter = 0.0f;
        private void Update()
        {
            if (!wasPickedUp || InGeneratorZone || onFlower) {
                return;
            }
            
            if (counter != -1) counter += Time.deltaTime;

            if (plantGameObject.activeSelf) {
                plantGameObject.transform.Rotate(0, -Time.deltaTime * 2, 0); //slightly rotate plant

                float newx = startingPos.x + (Mathf.Sin(Time.time * 1) * 1)/2000; //slightly change plant pos as hover effect
                float newy = startingPos.y + (Mathf.Sin(Time.time * 2) * 2)/2000;
                float newz = startingPos.z + (Mathf.Sin(Time.time * 0.5f) * 0.5f)/2000;

                plantGameObject.transform.localPosition = new Vector3(newx, newy, newz);
            }
            

            rb.isKinematic = true;

            if (counter > 30) {
                if (!InGeneratorZone) {
                    rb.isKinematic = false;
                    rb.useGravity = true;
                }
                wasPickedUp = false;
                bloxGameObject.SetActive(true);
                transparentGameObject.SetActive(false);
                plantGameObject.SetActive(false);
            }

        }

        protected virtual void OnTriggerEnter(Collider other)
        {
            var generatorZone = other.GetComponent<GeneratorZone>();
            if (!generatorZone || onFlower)
                return;

            if (InGeneratorZone)
                return;

            InGeneratorZone = true;

            plantGameObject.transform.localEulerAngles = startingRot;

            //Entering Sound
            audioSrc.PlayOneShot(transitionSound);

            var root = generatorZone.Root;
            root.AddBlox(this);

            bezierMeshGenerator.SetBezierEnd(root.CubicBezier.End);
            bezierMeshGenerator.gameObject.SetActive(true);

            bloxGameObject.SetActive(false);
            interactionManager.DeactivateAll();
            transparentGameObject.SetActive(false);
            plantGameObject.SetActive(true);
            if (plantGameObject.GetComponent<flower>() != null) {
                plantGameObject.GetComponent<flower>().RestartBlossomGrowth();
            }
            rb.isKinematic = true;
            boxCollider.isTrigger = false;
        }

        protected virtual void OnTriggerExit(Collider other)
        {
            var generatorZone = other.GetComponent<GeneratorZone>();
            if (!generatorZone || onFlower)
                return;

            if (!Selected)
                return;

            //Exit Sound
            audioSrc.PlayOneShot(transitionSound);

            InGeneratorZone = false;

            var root = generatorZone.Root;
            root.RemoveBlox(this);
            transform.SetParent(null);

            var allConnectors = root.allDiverge;
            foreach (var connector in allConnectors)
            {
                connector.GetComponent<ConnectorBlox>().DisconnectIfContains(this);
            }


            bloxGameObject.SetActive(false);
            interactions.DeactivateAll();
            transparentGameObject.SetActive(true);
            plantGameObject.SetActive(true);
            if (plantGameObject.GetComponent<flower>() != null) {
                plantGameObject.GetComponent<flower>().RestartBlossomGrowth();
            }
            bezierMeshGenerator.gameObject.SetActive(false);
            rb.isKinematic = true;
            boxCollider.isTrigger = false;
        }

        public void TryDisableKinematic()
        {
            rb.isKinematic = InGeneratorZone;
        }

        public void SetSelected(bool isSelected)
        {
            Selected = isSelected;
        }

        public void SetBezierStartToRoot()
        {
            bezierMeshGenerator.SetBezierStart(bezierStartRoot);
            ConnectedToRoot = true;
        }

        public void SetBezierStartToConnector()
        {
            bezierMeshGenerator.SetBezierStart(bezierStartConnector);
            ConnectedToRoot = false;
        }

        public void SetBezierEnd(CubicBezierPart bezierEndPart)
        {
            bezierMeshGenerator.SetBezierEnd(bezierEndPart);
        }

        public void SetSelectedNotRootConnected(){
            if (InGeneratorZone) return;
            bloxGameObject.SetActive(false);
            transparentGameObject.SetActive(true);
            plantGameObject.SetActive(true);
            if (plantGameObject.GetComponent<flower>() != null) {
                plantGameObject.GetComponent<flower>().RestartBlossomGrowth();
            }
            rb.isKinematic = true;
        }

        private void OnSelectEntered(SelectEnterEventArgs args)
        {
            if (!args.interactorObject.transform.name.ToLower().Contains("spawner"))
            {
                if (!wasPickedUp) {
                    wasPickedUp = true;
                    counter = -1;
                    SetSelectedNotRootConnected();
                    grabInteractable.selectEntered.AddListener(OnSelectEntered);
                } else counter = -1;
            }
        }

        private void OnSelectExit(SelectEnterEventArgs args)
        {
            if (!args.interactorObject.transform.name.ToLower().Contains("spawner"))
            {
                if (!wasPickedUp) {
                    SetSelectedNotRootConnected();
                    grabInteractable.selectEntered.AddListener(OnSelectExit);
                }
                ResetCounter();
            }
        }

        public void ResetCounter() {
            counter = 0.0f;
        }

        private void OnGrabbed(SelectEnterEventArgs args)
        {
            interactions.DeactivateAll();
            grabInteractable.selectEntered.AddListener(OnGrabbed);
        }


        public void SetScale(float scale)
        {
            if (plantGameObject.name == "Capsule") {
                scaleVal = scale * 0.25f;
                this.PlantGameObject.transform.localScale = new Vector3(scaleVal, scaleVal / 2 + 0.005f, scaleVal);
            } else {
                scaleVal = scale * 75f;
                this.PlantGameObject.transform.localScale = new Vector3(scaleVal, scaleVal, scaleVal);
            }

            audioSrc.PlayOneShot(scalingSound);
        }

        public void ShowError()
        {
            system.Play();
        }
    }
}