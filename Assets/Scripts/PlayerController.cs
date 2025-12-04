using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    [SerializeField] float moveSpeed = 5f; // 移動速度
    Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ; // X,Z回転を固定
    }

    void Update()
    {
        // カメラ基準の前方向と右方向を取得
        Vector3 cameraForward = Vector3.Scale(Camera.main.transform.forward, new Vector3(1, 0, 1)).normalized;
        Vector3 cameraRight = Vector3.Scale(Camera.main.transform.right, new Vector3(1, 0, 1)).normalized;

        Vector3 moveDir = Vector3.zero;
        if (Input.GetKey(KeyCode.W))
        {
            moveDir += cameraForward;
        }
        if (Input.GetKey(KeyCode.S))
        {
            moveDir -= cameraForward;
        }
        if (Input.GetKey(KeyCode.D))
        {
            moveDir += cameraRight;
        }
        if (Input.GetKey(KeyCode.A))
        {
            moveDir -= cameraRight;
        }

        moveDir.Normalize(); //斜め移動でも速度一定

        rb.velocity = moveDir * moveSpeed + new Vector3(0, rb.velocity.y, 0); // y方向の速度は保持

        // 移動方向に応じて回転
        if (moveDir != Vector3.zero)
        {
            Quaternion targetRot = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, 10f * Time.deltaTime);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            SceneManager.LoadScene("ResultScene");
        }
    }
}
