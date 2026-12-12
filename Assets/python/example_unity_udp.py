import cv2
import math
import mediapipe as mp
import numpy as np
import socket
import time
import sys

def list_update(lst, var):
    lst = np.append(lst, var)
    lst = np.delete(lst, [0])
    return lst

def vector_2d_angle(v1, v2):
    v1_x, v1_y = v1
    v2_x, v2_y = v2
    try:
        angle_ = math.degrees(math.acos((v1_x*v2_x+v1_y*v2_y)/(((v1_x**2+v1_y**2)**0.5)*((v2_x**2+v2_y**2)**0.5))))
    except:
        angle_ = 180
    return angle_

def hand_angle(hand_):
    angle_list = []
    # thumb 大拇指角度
    angle_ = vector_2d_angle(
        ((int(hand_[0][0])- int(hand_[2][0])),(int(hand_[0][1])-int(hand_[2][1]))),
        ((int(hand_[3][0])- int(hand_[4][0])),(int(hand_[3][1])- int(hand_[4][1])))
    )
    angle_list.append(angle_)
    # index 食指角度
    angle_ = vector_2d_angle(
        ((int(hand_[0][0])-int(hand_[6][0])),(int(hand_[0][1])- int(hand_[6][1]))),
        ((int(hand_[7][0])- int(hand_[8][0])),(int(hand_[7][1])- int(hand_[8][1])))
    )
    angle_list.append(angle_)
    # middle 中指角度
    angle_ = vector_2d_angle(
        ((int(hand_[0][0])- int(hand_[10][0])),(int(hand_[0][1])- int(hand_[10][1]))),
        ((int(hand_[11][0])- int(hand_[12][0])),(int(hand_[11][1])- int(hand_[12][1])))
    )
    angle_list.append(angle_)
    # ring 無名指角度
    angle_ = vector_2d_angle(
        ((int(hand_[0][0])- int(hand_[14][0])),(int(hand_[0][1])- int(hand_[14][1]))),
        ((int(hand_[15][0])- int(hand_[16][0])),(int(hand_[15][1])- int(hand_[16][1])))
    )
    angle_list.append(angle_)
    # pink 小拇指角度
    angle_ = vector_2d_angle(
        ((int(hand_[0][0])- int(hand_[18][0])),(int(hand_[0][1])- int(hand_[18][1]))),
        ((int(hand_[19][0])- int(hand_[20][0])),(int(hand_[19][1])- int(hand_[20][1])))
    )
    angle_list.append(angle_)
    return angle_list

def hand_pos(finger_angle):
    f1, f2, f3, f4, f5 = finger_angle
    
    if f1<50 and f2<50 and f3<50 and f4<50 and f5<50:
        return 5
    elif f1>=50 and f2<50 and f3>=50 and f4>=50 and f5>=50:
        return 1
    elif f1<50 and f2<50 and f3>=50 and f4>=50 and f5>=50:
        return 7
    elif f1>=50 and f2<50 and f3<50 and f4<50 and f5<50:
        return 4
    elif f1<50 and f2<50 and f3<50 and f4>=50 and f5>=50:
        return 8
    elif f1>=50 and f2<50 and f3<50 and f4>=50 and f5>=50:
        return 2
    elif f1>=50 and f2>=50 and f3>=50 and f4>=50 and f5>=50:
        return 0
    elif f1<50 and f2>=50 and f3>=50 and f4>=50 and f5<50:
        return 6
    elif f1>=50 and f2<50 and f3<50 and f4<50 and f5>=50:
        return 3
    elif f1<50 and f2<50 and f3<50 and f4<50 and f5>=50:
        return 9 
    else:
        return 99

def udp_client(server_ip, server_port, cam_id):
    """使用 UDP 傳送手勢數據"""
    try:
        client_socket = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
        print(f"✅ UDP 客戶端已初始化，準備發送至 {server_ip}:{server_port}")
    except Exception as e:
        print(f"❌ UDP 初始化失敗: {e}")
        return

    width, height = 1280, 720
    
    try:
        cam = cv2.VideoCapture(cam_id, cv2.CAP_DSHOW)
        cam.set(cv2.CAP_PROP_FRAME_WIDTH, width)
        cam.set(cv2.CAP_PROP_FRAME_HEIGHT, height)
        cam.set(cv2.CAP_PROP_FPS, 30)
        cam.set(cv2.CAP_PROP_FOURCC, cv2.VideoWriter_fourcc(*'MJPG'))
        
        if not cam.isOpened():
            print("❌ 無法打開攝像頭")
            return
    except Exception as e:
        print(f"❌ 攝像頭錯誤: {e}")
        return

    mp_hands = mp.solutions.hands
    mp_drawing = mp.solutions.drawing_utils

    poselist_main = np.zeros(3, dtype=int)
    poselist_sub = np.zeros(3, dtype=int)
    pose_main_sure1 = pose_sub_sure1 = 0

    unshake = 2
    r1_xlist = np.zeros((unshake+1), dtype=int)
    r1_ylist = np.zeros((unshake+1), dtype=int)
    l1_xlist = np.zeros((unshake+1), dtype=int)
    l1_ylist = np.zeros((unshake+1), dtype=int)

    prev_frame_time = 0
    fps = 0

    try:
        with mp_hands.Hands(
            model_complexity=0,
            min_detection_confidence=0.5,
            max_num_hands=2,
            min_tracking_confidence=0.5) as hands:
            
            while True:
                ret, img = cam.read()
                if not ret:
                    print("⚠️ 無法讀取影像幀")
                    break

                new_frame_time = time.time()
                fps = 1/(new_frame_time-prev_frame_time) if prev_frame_time > 0 else 0
                prev_frame_time = new_frame_time

                imgRGB = cv2.cvtColor(img, cv2.COLOR_BGR2RGB)
                results = hands.process(imgRGB)

                cv2.putText(img, f"FPS: {int(fps)}", (10, 30), cv2.FONT_HERSHEY_SIMPLEX, 1, (0, 255, 0), 2)

                if results.multi_hand_landmarks:
                    for hand, hand_landmarks in zip(results.multi_handedness, results.multi_hand_landmarks):
                        handtype = hand.classification[0].index
                        finger_points = []
                        
                        for point in hand_landmarks.landmark:
                            x = int(point.x * width)
                            y = int(point.y * height)
                            finger_points.append((x, y))

                        if finger_points:
                            finger_angle = hand_angle(finger_points)
                            
                            if handtype == 0:  # 右手
                                pose_main1 = hand_pos(finger_angle)
                                poselist_main = list_update(poselist_main, pose_main1)
                                if np.max(poselist_main) == np.min(poselist_main):
                                    pose_main_sure1 = int(np.max(poselist_main))
                                
                                xm0, ym0 = int(hand_landmarks.landmark[0].x*width), int(hand_landmarks.landmark[0].y*height)
                                r1_xlist = list_update(r1_xlist, xm0)
                                r1_ylist = list_update(r1_ylist, ym0)
                                xr1 = int(np.mean(r1_xlist))
                                yr1 = int(np.mean(r1_ylist))
                                
                                rhand_data = [xr1, height - yr1, 0, pose_main_sure1]
                                message = 'r' + str(rhand_data) + ']'
                                
                                try:
                                    client_socket.sendto(message.encode(), (server_ip, server_port))
                                    cv2.putText(img, f"Right: {pose_main_sure1}", (10, 70), 
                                               cv2.FONT_HERSHEY_SIMPLEX, 1, (0, 0, 255), 2)
                                except Exception as e:
                                    print(f"⚠️ 發送右手數據失敗: {e}")
                            else:  # 左手
                                pose_sub1 = hand_pos(finger_angle)
                                poselist_sub = list_update(poselist_sub, pose_sub1)
                                if np.max(poselist_sub) == np.min(poselist_sub):
                                    pose_sub_sure1 = int(np.max(poselist_sub))
                                
                                xs8, ys8 = int(hand_landmarks.landmark[0].x*width), int(hand_landmarks.landmark[0].y*height)
                                l1_xlist = list_update(l1_xlist, xs8)
                                l1_ylist = list_update(l1_ylist, ys8)
                                xl1 = int(np.mean(l1_xlist))
                                yl1 = int(np.mean(l1_ylist))
                                
                                lhand_data = [xl1, height - yl1, 0, pose_sub_sure1]
                                message = 'l' + str(lhand_data) + ']'
                                
                                try:
                                    client_socket.sendto(message.encode(), (server_ip, server_port))
                                    cv2.putText(img, f"Left: {pose_sub_sure1}", (10, 110), 
                                               cv2.FONT_HERSHEY_SIMPLEX, 1, (255, 0, 0), 2)
                                except Exception as e:
                                    print(f"⚠️ 發送左手數據失敗: {e}")

                        mp_drawing.draw_landmarks(img, hand_landmarks, mp_hands.HAND_CONNECTIONS)

                cv2.imshow("Hand Recognition", img)
                if cv2.waitKey(1) & 0xFF == 27:  # ESC 退出
                    break

    except KeyboardInterrupt:
        print("\n👋 用戶中止程序")
    except Exception as e:
        print(f"❌ 程序錯誤: {e}")
    finally:
        cam.release()
        client_socket.close()
        cv2.destroyAllWindows()
        print("✅ 資源已清理")

if __name__ == "__main__":
    print("🚀 啟動手勢辨識系統（UDP 模式）")
    SERVER_IP = "127.0.0.1"   # 本機測試；改為 "YOUR_IP" 進行遠端連接
    SERVER_PORT = 8080
    CAM_ID = 0
    
    udp_client(SERVER_IP, SERVER_PORT, CAM_ID)
