using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{

    // 移動Actionをインスペクターから編集できるようにする
    [Header("移動方法"),SerializeField] private InputAction InputAction;
    // ジャンプActionをインスペクターから編集できるようにする
    [Header("ジャンプ"), SerializeField] private InputAction JumpAction;
    //キャラクターコントローラーオブジェクト
    [SerializeField] private CharacterController Controller;
    [SerializeField] private Transform Respown;
    [Header("移動速度"), SerializeField] private float Speed;
    [Header("振り向き時間"), SerializeField] private float RTime = 1f;
    [Header("ジャンプする瞬間の速さ"),SerializeField] private  float Jumpspeed = 1f;
    [Header("重力加速度"), SerializeField] private float gravity = 15;
    [Header("落下時の速さ制限"), SerializeField] private float FallSpeed = 2;
    [Header("落下の初速"), SerializeField] private float initFallSpeed = 2;

    [Header("プレイヤーアニメーター"), SerializeField] private Animator _animetor;
    [Header("アニメーターのパラメータ名"),SerializeField] private string name;

    [Header("カメラ"),SerializeField] private Camera camera;
    private float verticalVelocity = 0f;
    private bool isGroundPrev;
    private Transform _transform;
    private float _turnVelocity;
    /// <summary>ダメージを食らっているか</summary>
    private bool isDamage;
    // Start is called before the first frame update
    void Start()
    {
        InputAction.Enable();
        JumpAction.Enable();
        JumpAction.performed += OnPerformed;
        _transform = transform;
        
    }
    
    /// <summary>ジャンプAction</summary>
    private void OnPerformed(InputAction.CallbackContext context)
    {
        if (!context.performed || !Controller.isGrounded) return;
        //Debug.Log("aaa");
        GameManager.Instance.Jumpse();
        
        verticalVelocity = Jumpspeed;
    }
    // Update is called once per frame
    private void Update()
    {
        //地上判定を取得
        var isGrounded = Controller.isGrounded;
        if(isGrounded && !isGroundPrev)
        {
            verticalVelocity = -initFallSpeed;
        }
        else if (!isGrounded)
        {

            verticalVelocity -= gravity * Time.deltaTime;

            if (verticalVelocity < -FallSpeed)
                verticalVelocity = -FallSpeed;
            
        }
        _animetor.SetBool("OnAir", !isGrounded);
        isGroundPrev = isGrounded;
        //キー入力を取得
        var input = InputAction.ReadValue<Vector3>();
        var cameraAngleY = camera.transform.eulerAngles.y;
        //キー入力を画面に合うように変更する
        var moveVelocity = new Vector3(input.x * Speed, verticalVelocity,input.y * Speed);

        moveVelocity = Quaternion.Euler(0,cameraAngleY,0) * moveVelocity;
        //オブジェクトを移動させる
        Controller.Move(moveVelocity * Time.deltaTime);

        if(input != Vector3.zero)
        {
            //移動入力を行う
            var targetAngleY = -Mathf.Atan2(input.y, input.x) * Mathf.Rad2Deg + 90;
            targetAngleY += cameraAngleY;
            var angleY = Mathf.SmoothDampAngle(_transform.eulerAngles.y, targetAngleY, ref _turnVelocity, RTime);
            _transform.rotation = Quaternion.Euler(0, angleY, 0);
        }
        _animetor.SetFloat(name, Mathf.Abs(input.x) + Mathf.Abs(input.y));
    }

    
    private void OnTriggerEnter(Collider hit)
    {
        var component = hit.gameObject.GetComponent<ObjectHitAction>();
        var component_Ghost = hit.gameObject.GetComponent<Ghost>();
        Debug.Log("当たった");
        if (component != null)
        {
            component.HitAction();
            
            Debug.Log($"hit:{hit.gameObject.name}");
        }
        else if(component_Ghost != null)
        {
            Debug.Log($"hit{hit.gameObject.name}");
            Damage();
            component_Ghost.DamageAction();
        }
        else
        {
            Debug.Log($"component:{component}");
        }

    }
    private void OnTriggerExit(Collider hit)
    {
        //var component = hit.gameObject.GetComponent<Ghost>();
        var component = hit.gameObject.GetComponentInChildren<Ghost_trigger>();
        if (component != null)
        {
            Debug.Log($"hit{hit.gameObject.name}");
            component.ExitAction();
        }
        else
        {
            //Debug.Log($"Exitnull");
        }
    }

    private void Damage()
    {
        //_animetor.SetBool();
        if(!isDamage)
        {
            isDamage = true;
            StartCoroutine("DamageDown");
            Debug.Log($"<color=black>処理されている</color>");
        }
        
    }
    

    /// <summary>ダメージコルーチン</summary>
    /// <returns></returns>
    IEnumerator DamageDown()
    {
        _animetor.Play("Death");
        InputAction.Disable();
        Controller.enabled = false;
        GameManager.Instance.Damagese();
        yield return new WaitForSeconds(2f);
        gameObject.transform.position = Respown.position;
        gameObject.transform.eulerAngles = Respown.eulerAngles;
        Debug.Log($"<color=red>gameObject.transform.position = {Respown.position};gameObject.transform.eulerAngles = {Respown.eulerAngles};</color>");
        Debug.Log($"<color=red>{gameObject.transform.position} = {Respown.position};{gameObject.transform.eulerAngles} = {Respown.eulerAngles};</color>");
        Debug.Log($"<color=red>レスポーンした</color>");
        _animetor.Play("Idle_A");
        InputAction.Enable();
        Controller.enabled = true;
        isDamage = false;
    }

    private void OnDestroy()
    {
        InputAction.Disable();
        JumpAction.Disable();
        JumpAction.performed -= OnPerformed;
    }
}
