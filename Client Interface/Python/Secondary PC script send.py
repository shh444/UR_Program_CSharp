########################################################
#UR Academy Interfaces Training
#Module 5: Client Interfaces - SAMPLE ANSWER
#
# Created by:       ESP @ URJP
# Last modified:    2019/6/20
# Version:          1.0
# Python Version:   2.7
#########################################################

import socket
#Please write robot IP
HOST = '192.168.0.31'
PORT = 30002

s = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
s.setsockopt(socket.SOL_SOCKET, socket.SO_REUSEADDR, 1)
s.connect((HOST, PORT))
print("Connected to Universal Robots Client Interface (Port:" + str(PORT) + ")\n")
print("Please check if it is remote mode with E-Series\n")
#Send URScript
#urscript = 'popup("Test")\r\n'

urscript = """
def move():
cp = get_actual_tcp_pose()
movel(cp)
cp[2]=cp[2]+0.02
sleep(5)
movel(cp)
end\n"""

s.send(urscript)
s.close()
