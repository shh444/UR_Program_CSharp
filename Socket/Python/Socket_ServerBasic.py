########################################################
# UR Academy Interfaces Training
# Module 4: Socket Communication - SAMPLE ANSWER
#
# Created by:       ESP @ URJP
# Modified by:      Hesu @ URKR
# Last modified:    2019/9/23
# Version:          1.1
# Python Version:   2.7
#########################################################

import socket


#Please Change IP Address and port
HOST = '192.168.0.184'
PORT = 2333

s = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
s.setsockopt(socket.SOL_SOCKET, socket.SO_REUSEADDR, 1)
s.bind((HOST, PORT))
s.listen(1)
# Begin Listening
print("Listening...")

#Waiting connect
conn, addr = s.accept()

print("Connected to {}".format(addr))

#data receive
data = conn.recv(1024)
print("\nData received: ", data)

#ready receive and data send
if data=="ready":
    data = "[-0.02, 0.03,30]"
    conn.send(data)
    print("Data sent: ", data)
else:
    print("\nPlease ask robot to give ready")
    conn.send("error")

s.close()
