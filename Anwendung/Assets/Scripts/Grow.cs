using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering;

namespace blox
{
    public class Grow : MonoBehaviour
    {
        [SerializeField] private float maxScale = 1.0f;
        [SerializeField] private float scaleRate = 0.2f;
        private Level2 level2;
        private Level3 level3;

        private Transform hmd_loaction;

        private time_manager time_manager;

        private int age = -1;
        private int day_planted = 0;
        public int days_required = 4; //sets max growth per day (1 if 1, .2 if 5, ...)
        private float watered = 0.0f;
        private bool space = true;
        public float lightLevel = 0.0f;

        private flower[] flowers;
        private bool flowers_grown = false;

        private GameObject beet;
        private Water_Space_Manager water_status;
        private Image sign1;
        private Image sign2;
        private Image sign3;

        //!TODO ground type and Light

        public float currentScale = 0.01f;
        public float dayStartScale = 0.01f;

        void Start() {
            if (GameObject.Find("Level2Script") != null) level2 = GameObject.Find("Level2Script").GetComponent<Level2>();
            else if (GameObject.Find("TutorialAndTasks") != null) level3 = GameObject.Find("TutorialAndTasks").GetComponent<Level3>();
            hmd_loaction = GameObject.Find("VR Camera").transform;

            Vector3 directionToPlayer = hmd_loaction.position - transform.position;
            directionToPlayer.y = 0f;

            if (directionToPlayer.sqrMagnitude > 0.01f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(directionToPlayer);
                transform.rotation = targetRotation;
            }

            beet = transform.GetChild(0).GetChild(0).gameObject;
            water_status = beet.GetComponent<Water_Space_Manager>();
            beet.SetActive(true);

            beet.transform.localScale = new Vector3 (0.1125f / currentScale, 0.50f / currentScale, 0.12f / currentScale);

            sign1 = beet.transform.GetChild(0).GetChild(0).GetComponent<Image>(); // Water
            sign2 = beet.transform.GetChild(0).GetChild(1).GetComponent<Image>(); // Space
            sign3 = beet.transform.GetChild(0).GetChild(2).GetComponent<Image>(); // Sun
             
            lightLevel = SampleLightAtPosition(transform.position);

            sign1.color = new Color (1, 0, 0, 1);

            time_manager = GameObject.Find("Bed").GetComponent<time_manager>();
            day_planted = time_manager.day;

            flowers = GetComponentsInChildren<flower>();

            for (int i = 0; i < flowers.Length; i++) {
                flowers[i].SetToZero();
            }

            transform.localScale = new Vector3(currentScale, currentScale, currentScale);

            space = water_status.space;
            if (space) sign2.color = new Color (0, 1, 0, 1);
            else sign2.color = new Color (1, 0, 0, 1);

            maxDayScale = 1 / days_required;

            if (level2 != null) level2.AddPlant(this);
            if (level3 != null) level3.AddPlant(this);
            if (days_required <= 1) scaleRate = 1.0f;
        }


        float targetScale;
        float maxDayScale;
        void Update()
        {
            if (age != time_manager.day - day_planted) {    //on new day
                water_status.watered = 0.0f;                //was not watered yet
                watered = 0.0f;
                sign1.color = new Color (1, 0, 0, 1);
                age = time_manager.day - day_planted;       //set current age
                maxDayScale = currentScale + scaleRate * lightLevel;        //set scale that can be achieved today
                dayStartScale = currentScale;
            }

            if (!flowers_grown && currentScale >= maxScale) {
                for (int i = 0; i < flowers.Length; i++) {
                    flowers[i].RestartBlossomGrowth();
                }
                flowers_grown = true;
            }
            

            if (watered != water_status.watered) { // when plant was watered
                watered = water_status.watered;
                lightLevel = SampleLightAtPosition(transform.position);//update lighlevel, if was moved
                maxDayScale = dayStartScale + scaleRate * lightLevel;

                float x = 1 - watered;
                float y = watered;

                sign1.color = new Color (x, y, 0, 1);
                if (days_required > 0) targetScale = dayStartScale + watered / days_required;
                else targetScale = watered;
            }

            if (space != water_status.space) {
                space = water_status.space;

                if (space) sign2.color = new Color (0, 1, 0, 1);
                else sign2.color = new Color (1, 0, 0, 1);
            }
            
            if (!(currentScale < maxScale) || !(currentScale < maxDayScale) || !space) //check if already max sacle/size and check scale for the day
                return;

            if (currentScale < targetScale && currentScale < maxDayScale) //grow if current sclae is smaller than target
            {
                currentScale += (scaleRate * watered) * Time.deltaTime;
                currentScale = Mathf.Min(maxDayScale, Mathf.Min(currentScale, targetScale));
                transform.localScale = Vector3.one * currentScale;
            }
            

            transform.localScale = new Vector3(currentScale, currentScale, currentScale);

            
            beet.transform.localScale = new Vector3 (0.1125f / currentScale, 0.50f / currentScale, 0.12f / currentScale);
        }

        
        public float SampleLightAtPosition(Vector3 position)
        {
            SphericalHarmonicsL2 sh;
            LightProbes.GetInterpolatedProbe(position, null, out sh);

            // Sehr vereinfachte Helligkeitsschätzung aus den SH-Daten:
            float r = sh[0, 0];
            float g = sh[1, 0];
            float b = sh[2, 0];

            float light = Mathf.Min(1, ((r + g + b) / 3f));
            if (light > 0.1f) {
                light = 1f;
            } else if (light > 0.07f) {
                light = 0.75f;
            } else {
                light = 0f;
            }

            // Durchschnittliche Lichtintensität über alle Farbkanäle
            float x = 1 - light;
            sign3.color = new Color (x, light, 0, 1); //change color towards green the more watered

            return light;
        }
    }
}