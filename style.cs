*{
    margin:0;
    padding: 0;
    box-sizing: border-box;
}
body{
    font-family: Arial, Helvetica, sans-serif;
    background-color: #f4f6f9;
    color:#333333;
    line-height: 1.6;
    padding: 20px;
}

hr {
    display: none;
}

header{
    background-color:#333333 ;
    color: #f4f6f9;
    padding: 20px;
    border-radius: 8px;
    margin-bottom:20px;
}
header h1 {
    font-size: 1.5rem;
    font-weight: normal;
}
    footer{
        text-align: center;
        padding: 20px;
        color: azure;
        font-size: 0,875rem;
        margin-top: 30px;
    }

    body{
        display: flex;
        flex-wrap:wrap ;
        gap: 20px;
    }
    header, footer{
        width: 100%;
    }
    aside{
        flex: 1;
        min-width: 20px;
        background-color: rgba(129, 129, 115, 0.329);
        padding: 20px;
        border-radius: 8px;
        border:  1px solid #ffff;
        height: fit-content;
        
    }

    aside h3 {
    
        font-size: 1.1rem;
        margin-bottom: 15px;
        color: #00000081;
    }
    aside ul{
        list-style: none;
    }
    aside li{
        margin-bottom: 10px;
    }
    aside a{
        text-decoration: none;
        color: #6d4a4a;
        font-size: 0.95rem;
    }

    aside a:hover{
    text-decoration: underline;
    }

    main{
        flex: 3;
        min-width: 30px;
        display: flex;
        flex-direction: column;
        gap: 20px;
    }
    section{
        background-color: #c2b5b5b9;
        padding: 25px;
        border-radius: 8px;
        border: 1px solid #b8b4b4;
    }
    section h2 {
        font-size: 1.25rem;
        margin-bottom: 20px;
        color: #5e5757;
        border-bottom: 2px solid #706868;
        padding-bottom: 10px;
    }
    form label{
        font-weight: 600;
        font-size: 0.875rem;
        color: #696565;

    }
    input[type= "text"],
    input[type= "number"],
    input[type= "date"],
    select{

        width: 100%;
        padding: 10px;
        margin-top: 5px;
        border: 1px solid #998f8f;
        border-radius: 6px;
        font-size: 0.95rem;
    }
    input:focus, select:focus{
        outline: none;
        border-color: #706868;

    }
    button{
        padding: 10px 20px;
        border: none;
        border-radius: 6px;
        font-size: 0.95rem;
        cursor: pointer;
        margin-right: 10px;
    }
    button[type="submit"]{
        background-color: #918c8c;
        color: #000000;
    }
    button[type="submit"]:hover{
        background-color: #aaa2a2;
    }
    button[type="reset"]{
        background-color: #f3ebeb;
        color: #000000;
    }

            button[type="reset"]{
                background-color: #a39a9a;
        
    
            }
            table{
                width: 100%;
                border-collapse:collapse ;
                margin-top: 10px;
                font-size: 0.9rem;
            }
            
            table,th, td{
                border:none;
            }

            thead{
                background-color: #b8b4b4;

            }
            th, td {
                padding: 12px 15px;
                text-align: left;
                border-bottom: 1px solid #a5a5a5;
            }
            th{
                color: #f7e3e3;
                font-weight: 600;
            }
            
            tbody tr :nth-child(even){
                background-color: #c9c8c8;
                
            }
            tbody tr:hover {
                background-color: #bdb3b3;
            }

            tfoot{
                background-color: #c2c2c2;
            }
            
            tfoot td {
                border-bottom: none;
            }