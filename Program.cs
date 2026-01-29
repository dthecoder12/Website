<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <title>A Sample Table</title>
    <style>
        body {
            font-family: Arial, Helvetica, sans-serif;
            background-color: #f4f4f4;
        }
        h2 {
            text-align: center;
            color: blue;
        }
        table {
            width: 70%;
            margin: 0 auto;
            border-collapse: collapse;
            background-color: #cfdede;
        }
        td {
            border: 1px solid gray;
            vertical-align: top;
            padding: 10px;
        }
        ul, ol {
            color: blue;
        }
        a {
            color: blue;
        }
        .footer {
            text-align: center;
            margin-top: 10px;
            color: blue;
            font-size: 0.9em;
        }
        img {
            width: 150px;
        }
    </style>
</head>
<body>

<h2>A Sample Table</h2>

<table>
    <tr>
        <td>
            <strong>I like the following drinks:</strong>
            <ul>
                <li>Coffee</li>
                <li>Tea</li>
                <li>Milk</li>
            </ul>
        </td>
        <td>
            <strong>I like the following fruits:</strong>
            <ol type="a">
                <li>Apple</li>
                <li>Orange</li>
                <li>Pear</li>
            </ol>
        </td>
        <td>
            <strong>I like the following programming languages:</strong>
            <ul>
                <li>Java
                    <ul>
                        <li>It is a pure OOP language.</li>
                    </ul>
                </li>
                <li>C++
                    <ul>
                        <li>It is developed based on C.</li>
                    </ul>
                </li>
                <li>C#
                    <ul>
                        <li>It is from Microsoft.</li>
                    </ul>
                </li>
            </ul>
        </td>
    </tr>
    <tr>
        <td>
            <strong>The animals below are alpacas:</strong><br><br>
            <img src="https://upload.wikimedia.org/wikipedia/commons/7/7b/Alpaca_%28Vicugna_pacos%29.jpg" alt="Alpaca">
        </td>
        <td>
            <a href="https://www.google.com" target="_blank">
                This is a link to Google for you to search more information of alpacas
            </a>
        </td>
        <td>
            <a href="mailto:someone@example.com">
                You can email me if you want to contact with me.
            </a>
        </td>
    </tr>
</table>

<div class="footer">
    last updated: Jan 25, 2019
</div>

</body>
</html>
