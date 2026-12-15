import react from "react";
import { useNavigate } from "react-router-dom";
import { useState, useRef } from "react";
import { RegisterUser } from "../services/AuthService";
function LoginReg() {
    const navigate = useNavigate();
    const [form, setform] = useState({
        FullName: "",
        Email: "",
        UserName: "",
        Password: "",
        confirmPassword: ""


    });
    const NameRef = useRef(null);
    const EmailRef = useRef(null);
    const UserNameRef = useRef(null);
    const PasswordRef = useRef(null);
    const confirmPasswordREf = useRef(null);
    function handleChange(e) {
        setform({
            ...form,
            [e.target.name]: e.target.value
        });
    }
    async function saveform(e) {
        e.preventDefault();
        if(form.FullName === ""){
            alert("please enter your name");
            NameRef.current.focus();
            return;
        }
        if (form.Email === "") {
            alert("Please Enter your Email");
            EmailRef.current.focus();
            return;
        }
        if (form.UserName === "") {
            alert("Please Enter your Username");
            UserNameRef.current.focus();
            return;
        }
        if (form.Password === "") {
            alert("Please Enter your Password");
            PasswordRef.current.focus();
            return;
        }
        if (form.confirmPassword === "") {
            alert("Please Enter your Confirm Password");
            confirmPasswordREf.current.focus();
            return;
        }
        const registration ={
            FullName :form.FullName,
            Email: form.Email,
            UserName:form.UserName,
            Password: form.Password,
            confirmPassword: form.confirmPassword
        };
        try {
            const response = await RegisterUser(registration);
          
            console.log("Saved Successfully", response.data);
            alert("registration successful");
            navigate("/login");

        }
      
  catch (error) {
                console.error("Full Error:", error);

                if (error.response) {
                    console.log("Status:", error.response.status);
                    console.log("API Error:", error.response.data);
                    alert(JSON.stringify(error.response.data));
                }
                else if (error.request) {
                    console.log("No response from API:", error.request);
                    alert("Backend API is not responding");
                }
                else {
                    console.log("Error:", error.message);
                    alert(error.message);
                }
            }

        
    /*    console.log(form.FullName);*/
    }

    return (
        <form onSubmit={saveform }>
            <div className="container min-vh-100 d-flex justify-content-center align-items-center">

                <div className="card shadow p-4" style={{ width: "500px" }}>

                    <h3 className="text-center mb-4">Register</h3>
            <div >
                <label className="form-label">FullName</label>
                        <input type="text"
                            name="FullName"
                            value={form.FullName}
                            placeholder="Enter your name"
                            onChange={handleChange}
                            ref={NameRef}
                            className="form-control"
                />
            </div>
            <div >
                <label className="form-label">Email Address</label>
                        <input type="text"
                            name="Email"
                            value={form.Email}
                            placeholder="Enter your Email"
                            onChange={handleChange}
                            ref={EmailRef}
                            className="form-control"
                />
            </div>
            <div >
                <label className="form-label">UserName</label>
                        <input type="text"
                            value={form.UserName}
                            name="UserName"
                       
                    className="form-control"
                            placeholder="Choose UserName"
                            onChange={handleChange}
                            ref={UserNameRef}
                />
            </div>
            <div>
                <label className="form-label">Password</label>
                        <input type="password"
                            name="Password"
                    
                            value={form.Password}
                    className="form-control"
                            placeholder="Enter Password"
                            onChange={handleChange}
                            ref={PasswordRef}
                />
            </div>
            <div >
                <label className="form-label">ConfirmPassword</label>
                        <input type="password"
                            name="confirmPassword"
                            value={form.confirmPassword}
                    className="form-control"
                            placeholder="Re-Enter Password"
                            onChange={handleChange}
                            ref={confirmPasswordREf}
                />
                    </div>
                    <div className="text-center mt-4">
                        <button className="btn btn-primary w-100" type="submit">Sign Up</button>
                    </div>
                
                </div>
            </div>
        </form>
    );

 
}
export default LoginReg;