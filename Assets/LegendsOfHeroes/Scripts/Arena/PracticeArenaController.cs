using UnityEngine;

namespace LegendsOfHeroes.Arena
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class PracticeArenaController : MonoBehaviour
    {
        [SerializeField] private Transform cameraPivot;
        [SerializeField] private float moveSpeed=5.5f, rotationSpeed=12f, gravity=-22f, lookSensitivity=.12f;
        private CharacterController motor;
        private Vector2 moveInput,lookInput;
        private float verticalSpeed,yaw,pitch=18f;
        private HeroCombat combat;
        public void SetMoveInput(Vector2 value)=>moveInput=Vector2.ClampMagnitude(value,1f);
        public void SetLookInput(Vector2 delta)=>lookInput=delta;
        public void SetAimInput(Vector2 value)
        {
            if(combat==null) combat=GetComponent<HeroCombat>();
            Vector3 forward=Quaternion.Euler(0,yaw,0)*Vector3.forward;
            Vector3 right=Quaternion.Euler(0,yaw,0)*Vector3.right;
            Vector3 direction=right*value.x+forward*value.y;
            if(direction.sqrMagnitude>.12f && combat!=null) combat.SetAimDirection(direction.normalized);
        }
        private void Awake()
        {
            motor=GetComponent<CharacterController>();
            combat=GetComponent<HeroCombat>();
            if(cameraPivot==null && Camera.main!=null) cameraPivot=Camera.main.transform;
        }
        private void Update()
        {
#if UNITY_EDITOR || UNITY_STANDALONE
            if(moveInput.sqrMagnitude<.001f) moveInput=new Vector2(Input.GetAxisRaw("Horizontal"),Input.GetAxisRaw("Vertical"));
            if(Input.GetMouseButton(1)) lookInput+=new Vector2(Input.GetAxis("Mouse X"),Input.GetAxis("Mouse Y"))*8f;
            if(Input.GetKeyDown(KeyCode.Space)) BasicAttack();
            if(Input.GetKeyDown(KeyCode.Q)) UseSkill(0);
            if(Input.GetKeyDown(KeyCode.E)) UseSkill(1);
            if(Input.GetKeyDown(KeyCode.R)) UseSkill(2);
#endif
            yaw+=lookInput.x*lookSensitivity;
            pitch=Mathf.Clamp(pitch-lookInput.y*lookSensitivity,8f,55f);
            lookInput=Vector2.zero;
            Vector3 forward=Quaternion.Euler(0,yaw,0)*Vector3.forward;
            Vector3 right=Quaternion.Euler(0,yaw,0)*Vector3.right;
            Vector3 direction=forward*moveInput.y+right*moveInput.x;
            if(direction.sqrMagnitude>1f) direction.Normalize();
            if(direction.sqrMagnitude>.01f) transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(direction),rotationSpeed*Time.deltaTime);
            if(motor.isGrounded && verticalSpeed<0) verticalSpeed=-2f;
            verticalSpeed+=gravity*Time.deltaTime;
            MatchEquipmentSystem equipment=GetComponent<MatchEquipmentSystem>();
            float speedBonus=equipment!=null?equipment.MoveSpeedBonus:0f;
            Vector3 velocity=direction*(moveSpeed*(1f+speedBonus)); velocity.y=verticalSpeed;
            motor.Move(velocity*Time.deltaTime);
            if(cameraPivot!=null)
            {
                cameraPivot.position=transform.position+Vector3.up*1.55f;
                cameraPivot.rotation=Quaternion.Euler(pitch,yaw,0);
                cameraPivot.position-=cameraPivot.forward*5.5f;
            }
        }
        public void BasicAttack(){if(combat==null) combat=GetComponent<HeroCombat>(); if(combat!=null) combat.BasicAttack();}
        public void UseSkill(int slot){if(combat==null) combat=GetComponent<HeroCombat>(); if(combat!=null) combat.UseSkill(slot);}
        public void ResetMoveInput()=>moveInput=Vector2.zero;
    }
}