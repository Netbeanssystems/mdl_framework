function Write_data(str) {
    
	var alph= new Array("a","b","c","d","e","f","g","h","i","j","k","l","m","n","o","p","q","r","s","t","u","v","w","x","y","z");
	var iLen, sTemp, i, sAsc, sAsc_temp;
	sAsc = "";
	sTemp = "";
	str = str.toLowerCase();
    str = String(str);
	iLen = str.length;
	sTemp = "";
	ival=0
	for (var i = 0; i < iLen; i++) {	   
	    sAsc = String(sAsc);
	    sAsc_temp = String(sAsc_temp);
	    sAsc_temp = str.substring(i , i+1);
	    sAsc = sAsc_temp.charCodeAt();
	    sAsc = String(sAsc);
	    switch (sAsc.length) {
	        case 0:
	            sAsc = "000"
	            break;
	        case 1:
	            sAsc = "00" + sAsc
	            break;
	        case 2:
	            sAsc = "0" + sAsc
	            break;
	        default:
	            sAsc = sAsc
	    }
	    ival = ival + Math.round((i / 3), 0);
	    var ival_2 = ival + 2
	    if ((ival > 25) || (ival < 0)) {
	        ival = 0;
	    }

	    if (ival < 10) {
	        sTemp = sTemp + sAsc + alph[ival_2];
	        
	    }
	    else {
	        sTemp = sTemp + sAsc;
	    }
	}
	return sTemp

}


function Read_data(abc){
	var alph= new Array("a","b","c","d","e","f","g","h","i","j","k","l","m","n","o","p","q","r","s","t","u","v","w","x","y","z");
	abc = String(abc);
	for (var i = 0; i < 25; i++)
    {
        abc = abc.replace(alph[i], "");
        abc = abc.replace(alph[i], "");
	}
	
	var iLen, sTemp, i;
    abc = String(abc);
	iLen = abc.length;
	sTemp = "";
	sTemp = String(sTemp);

	for (var i = 0; i < iLen; i = i + 3)
    {
        sTemp = sTemp + String.fromCharCode((abc.substring(i, i + 3)));
    }
    alert(sTemp);
	return sTemp
    }