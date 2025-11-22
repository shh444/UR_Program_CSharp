#UR Controller Secondary Client Interface for UR Academy Interfaces Training
#This script was tested using Python 2.7 and Python 3.7
#Created by:	ESP @ URJP
#Last modified:	2019/3/22
#Version:		0.9.1

# encoding: utf-8

#DESCRIPTION
#This program connects to the UR controller's Secondary Client Interface (Port 30002) and retrieves the requested data
#This program can also send URScript commands to the Secondary Client Interface
#The program uses a series of lookup dictionaries to provide only the requested data
#Flexibility was given priority over performance

#HOW TO USE
#This program can be run from the command line / terminal or by calling various functions, including main()
#When run from a terminal use arguments: ursec.py <host ip> <number of cycles> <target data n, target data n+1 ...>
#The default is ursec.py 127.0.0.1 1 4 meaning one cycle of dataType = 4 (Cartesian data, aka TCP) on localhost.
#ursec.py 127.0.0.1 1 1 4 will get one cycle of dataType = 1 and 4 (Joint data and Cartesian data)

#NOTE: data is output in the order received from the robot, NOT the order it was requested

import socket
import struct
import sys

HOST = '192.168.0.31'
PORT = 30002
BUFFER_SIZE = 4096

LENGTH_SIZE = 4
TYPE_SIZE = 1
HEADER_SIZE = LENGTH_SIZE + TYPE_SIZE

#Names of each data type provided by the Secondary Interface datastream
#The keys (numbers) should be used to request target data (e.g., if you want Tool Data use target = 2)
dataNameDict = {
    0: "Robot Mode Data",
    1: "Joint Data",
    2: "Tool Data",
    3: "Masterboard Data",
    4: "Cartesian Info",
    5: "Kinematics Info",
    6: "Configuration Data",
    7: "Force Mode Data",
    8: "Additional Info",
    9: "Calibration Data",
    10: "Safety Data",
    11: "Tool Comm Info"
}

#The full datastream contents can be seen in the Excel file downloadable from the UR Support Site
#Article:   Remote Control Via TCP/IP - 16496
#URL:       https://www.universal-robots.com/how-tos-and-faqs/how-to/ur-how-tos/remote-control-via-tcpip-16496/
dataTypeDict = {
    0: ['uint64', 'bool', 'bool', 'bool', 'bool', 'bool', 'bool', 'bool', 'uchar', 'uchar', 'double', 'double', 'uchar'],
    1: ['double', 'double', 'double', 'float', 'float', 'float', 'float', 'uchar',
        'double', 'double', 'double', 'float', 'float', 'float', 'float', 'uchar',
        'double', 'double', 'double', 'float', 'float', 'float', 'float', 'uchar',
        'double', 'double', 'double', 'float', 'float', 'float', 'float', 'uchar',
        'double', 'double', 'double', 'float', 'float', 'float', 'float', 'uchar',
        'double', 'double', 'double', 'float', 'float', 'float', 'float', 'uchar'],
    2: ['uchar', 'uchar', 'double', 'double', 'float', 'uchar', 'float', 'float', 'uchar'],
    3: ['int', 'int', 'uchar', 'uchar', 'double', 'double', 'char', 'char',
        'double', 'double', 'float', 'float', 'float', 'float', 'uchar', 'uchar', 'char', #remove EuroMap67 values 'int', 'int', 'float', 'float',
        'uint32', 'uint8', 'uint8'],
    4: ['double', 'double', 'double', 'double', 'double', 'double',
        'double', 'double', 'double', 'double', 'double', 'double'],
    5: [None],
    6: ['double', 'double', 'double', 'double', 'double', 'double', 'double',
        'double', 'double', 'double', 'double', 'double', 'double',
        'int', 'int', 'int', 'int'],
    7: ['double', 'double', 'double', 'double', 'double', 'double', 'double'],
    8: ['bool', 'bool', 'bool'],
    9: [None],
    10: [None],
    11: ['bool', 'int', 'int', 'float', 'float']
}

#The value tuple contains data format info for struct.unpack() and how many bytes long that data is
dataFormatDict = {
    'double': ('!d', 8),
    'uint64': ('!Q', 8),
    'float': ('!f', 4),
    'uint32': ('!I', 4),
    'uint': ('!I', 4),
    'int': ('!i', 4),
    'uint8': ('!B', 1),
    'uchar': ('!B', 1),
    'char': ('!b', 1),
    'bool': ('!?', 1)
}

#unpack_data uses dictionaries to find the appropriate data name, data type, and data length in bytes
#dataNameDict contains names for printing to the screen
#dataTypeDict contains an array with the order and type the data comes from the controller
#dataFormatDict contains struct format info and byte length
def unpack_data(datatype, length, content):
    #print("Received " + str(length) + " bytes of type " + str(datatype) + " (" + dataNameDict.get(datatype, "other") + ") data.")
    data_pointer = 0
    output=[]
    format = dataTypeDict.get(datatype, [None])
    if format[0] != None:
        for f in format:
            fval = dataFormatDict.get(f)
            output.append(struct.unpack(fval[0], content[data_pointer:data_pointer + fval[1]])[0])
            data_pointer += fval[1]
    else:
        print("Invalid data type")
    return output

#rotation data from Secondary Interface doesn't match PolyScope.
# #The values are viable and scaling is not required but if desired rot_scale() scales the values to match PolyScope.
def rot_scale(rx, ry, rz):
    if ((abs(rx) >= 0.001 and rx < 0.0) or (abs(rx) < 0.001 and abs(ry) >= 0.001 and ry < 0.0) or \
            (abs(rx) < 0.001 and abs(ry) < 0.001 and rz < 0.0)):
        scale = 1 - 2 * pi / length([rx, ry, rz])
        output = [scale * rx, scale * ry, scale * rz]
    else:
        output = [rx, ry, rz]
    return output

#read the list of targets from the socket s and call the unpack_data() function
#if only one target, outputs that data only (single list)
#if multiple targets, outputs a list (list of lists)
def read(s, targets):
    output_flag = False
    output = []

    try:
        data = s.recv(BUFFER_SIZE)
    except:
        s.close()
        exit(3)

    while data:
        overall_length = (struct.unpack('!i', data[0:4]))[0]
        #check if using Python 2 or Python 3
        if sys.version_info[0] == 2:
            robot_messageType = (struct.unpack('!B', data[4]))[0]
        else:
            robot_messageType = data[4]
        data_pointer = 5

        # Check that a valid Secondary Interface datastream packet was received
        if int(robot_messageType) == 16:
            while data_pointer < overall_length:
                subpkg_length = (struct.unpack('!i', data[data_pointer:data_pointer+LENGTH_SIZE]))[0]
                subpkg_type = (struct.unpack('!B', data[data_pointer+LENGTH_SIZE:data_pointer+HEADER_SIZE]))[0]

                #Only unpack data that was requested via the targets list
                if subpkg_type in targets:
                    content = data[data_pointer+HEADER_SIZE:data_pointer+subpkg_length]
                    output.append(unpack_data(subpkg_type, subpkg_length, content))
                    output_flag = True

                data_pointer += subpkg_length

        if output_flag == True:
            #Return output as either a list of lists or a single list (i.e., don't return a list of lists with only one list element)
            if len(output) > 1:
                return output
            else:
                return output[0]

        try:
            data = s.recv(BUFFER_SIZE)
        except:
            break

#Single URScript commands are encoded and sent
#Multiple URScript commands are packaged in a function, encoded, then sent all as one
def send(s, data, multi=False):
    if multi == False:
        if isinstance(data, str):
            data = data.encode('utf-8')
        s.send(data)
    else:
        data = "def urscript():\n" + data + "end\n"
        data = data.encode('utf-8')
        s.send(data)

def connect(host):
    # Establish connection to controller
    s = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
    s.setsockopt(socket.SOL_SOCKET, socket.SO_REUSEADDR, 1)
    s.connect((host, PORT))
    print("Connected to Universal Robots Client Interface (Port:" + str(PORT) + ")\n")

    return s

#Main reads
def main(host = HOST, num = 1, target = 4):

    #Allow main() to be called with target as either a single int or a list of ints
    targets = []
    if isinstance(target, list):
        targets = target
    else:
        if len(sys.argv) < 4:
            targets.append(target)

    #Allow main to be called from the command line with arguments
    #Can accept any number of targets written consecutively with spaces (not as a list)
    #sys.argv takes precedence over arguments passed to main() or its defaults but will use those values if no command line argument is provided
    for arg in sys.argv:
        if sys.argv.index(arg) == 1:
            host = arg
        elif sys.argv.index(arg) == 2:
            num = int(arg)
        elif sys.argv.index(arg) >= 3:
            targets.append(int(arg))


    s = connect(host)
    print("here")
    for i in range(num):
        data = read(s, targets)
        print("Total data: ", data)

    s.close()

if __name__ == '__main__':
    main()