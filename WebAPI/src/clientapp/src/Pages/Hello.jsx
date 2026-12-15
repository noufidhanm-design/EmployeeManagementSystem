



import { useState, useRef } from "react";
import react from "react";

function Hello() {
    //const [name, setname] = useState("");
    //const [age, setage] = useState("");
    const [form, setform] = useState({
        name: "nn",
        age: "22",
        department: "it",
        gender:"fe"
    });

    const nameRef = useRef(null);
    const ageRef = useRef(null);
    //const departmentRef = useRef(null);
    //const genderRef = useRef(null);
    function clearForm() {
        form.name("");
        form.age("");
    }
    //const handleChange = (e) =>
    //{ setform({ ...form, [e.target.name]: e.target.value }); };
    const handleChange = (e) => {
        setform({
            ...form,
            [e.target.name]: e.target.value
        });
    };
     
    
    function saveform(e) {
        e.preventDefault();
        if (form.name === "") {
            alert("please enter your name");
            nameRef.current.focus();
            return;
        }

        if (form.age === "") {
            alert("please enter your age");
            ageRef.current.focus();
            return;
        }
        if (form.department === "") {
            alert("please select your department");
            return;
        }
        if (form.gender === "") {
            alert("please select your gender");
         
            return;

        }

        console.log(form.name);
        console.log(form.age);

        

        alert("your name is " + form.name + "  your age is " + form.age + "and department is" + form.department); 
    }
    return (
        <form onSubmit={saveform}>
        <div>
            <h2 className="fw-bold mb-3">Employee Details</h2>
            <div className="row g-2">
                <div className="col-md-6">
                    <label className="form-label"> Name</label>
                    <input type="text" className="form-control" placeholder="Enter your name"
                        name="name"
                        value={form.name}
                        ref={nameRef}
                        onChange={handleChange}
                    />
                </div>
                <div className="col-md-6">

             
                    <label className="form-label">Age</label>
                    <input type="text"
                        name="age" className="form-control"
                        placeholder="Enter your age"
                        value={form.age}
                        ref={ageRef}
                        onChange={handleChange} />

                </div>
            </div>
          
         
            <div className="col-md-6">              <label className="form-label">Department</label>
                {/*<input type="text" name="department"*/}
                {/*    className="form-control" placeholder="Enter your department"*/}
                {/*    value={form.department}*/}
                {/*    ref={departmentRef}*/}
                {/*    onChange={handleChange} />*/}
                <select name="department" className="form-select"
                    value={form.department}
                    onChange={handleChange}
                >
                    <option value="">select department</option>
                    <option value="IT">IT</option>
                <option value="HR">HR</option>
                <option value="Finance">Finance</option>
                </select>
            </div>  
            <div className="col-md-6">
                <select className="form-select" value={form.gender}
                    name="gender"
                    onChange={handleChange }
                >
                    <option value="">--select--</option>
                    <option value="male">Male</option>
                    <option value="female">Female</option>
                </select>
            </div>
            my name is {form.name} and my age is {form.age} department is {form.department} gender is {form.gender}
                <p>
                    <button type="submit" className="btn btn-primary">
                        Save
                    </button>
            </p>
            
            </div>
        </form>

    )

}
export default Hello;
//function Hello() {
//    const [name, setName] = useState("");
//    const [age, setAge] = useState("");
//    function clearform() {
//        setName("");
//        setAge("");
//    }
//    return (
//        <div>
//         Enter your Name
//            <input type="text" value={name} onChange={(e) => setName(e.target.value)} />
//            Enter your age
//            <input type="text" value={age} onChange={(e) => setAge(e.target.value)}/>
//            <h3>Your name is : {name}</h3>
//            <h3>Your age is : {age}</h3>
//            <button onClick={clearform}>Clear</button>
//        </div>

      
//    )
//}
//export default Hello;